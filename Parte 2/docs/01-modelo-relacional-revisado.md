# Modelo relacional revisado

Documento de planejamento e referência do schema B2A. O schema está implementado em `../database/01-schema.sql`, as views em `02-views.sql` e o seed/conferência em `03-seed.sql` e `04-verificar-integridade.sql`. Nenhum script SQL foi executado neste ambiente. O B4 implementou a leitura pública por ADO.NET; o B5 implementou a manutenção de membros, publicações, autoria e destaques; o B6 implementou projetos, coordenação, participação, estudantes e financiamentos; o B7 implementou os relatórios de financiamento por projeto, verba por pesquisador e destaques. A verba por pesquisador segue a decisão do grupo registrada em `02-decisoes-de-integridade-e-transacoes.md`: coordenação atual do projeto.

## 1. Princípios

1. `Membro` é a entidade base; `Pesquisador` e `Estudante` são subtipos. `Tecnico` é identificado por `TipoMembro = 'T'`, sem tabela própria.
2. O coordenador do projeto é uma FK única em `Projeto`; os demais pesquisadores ficam em `ParticipacaoProjeto`. A consulta pública une os dois sem duplicar.
3. Todos os tipos de membro podem ser autores e ter cinco destaques.
4. `Membro.Publicado` distingue **registro em preparação** de **perfil público válido**. Não é um sistema de aprovação.
5. O total de verba não é armazenado no projeto; é calculado a partir de `Financiamento`.
6. Exclusões são bloqueadas quando há vínculos, exceto a exclusão completa e explícita do estudante, que remove suas próprias relações na mesma transação.

## 2. Tabelas

| Tabela | PK | FKs e relações | Restrições principais |
|---|---|---|---|
| `Membro` | `MembroId INT IDENTITY` | — | `TipoMembro CHAR(1)` CHECK `P`, `E`, `T`; nome, formação, biografia, pretensões, foto e links obrigatórios; `Publicado BIT NOT NULL DEFAULT 0`; `UNIQUE (MembroId, TipoMembro)` para os subtipos |
| `Pesquisador` | `MembroId` | `(MembroId, TipoMembro)` → `Membro` | `TipoMembro = 'P'`; só pesquisador pode coordenar, orientar ou participar de projeto |
| `Estudante` | `MembroId` | `(MembroId, TipoMembro)` → `Membro` | `TipoMembro = 'E'`; `Nivel` CHECK `Graduacao`/`PosGraduacao`; `Situacao` CHECK `Ativo`/`Concluido`; `BolsistaIniciacaoCientifica BIT`; `EmExclusao BIT` (marcador interno de exclusão completa) |
| `Projeto` | `ProjetoId INT IDENTITY` | `CoordenadorId` → `Pesquisador` | `Situacao` CHECK `EmAndamento`/`Concluido`; coordenador NOT NULL; trigger impede trocar para um pesquisador que ainda está em `ParticipacaoProjeto`; sem coluna de total de verba |
| `ParticipacaoProjeto` | `(ProjetoId, PesquisadorId)` | `ProjetoId` → `Projeto`; `PesquisadorId` → `Pesquisador` | Demais pesquisadores; única por par; serviço/trigger impede o coordenador de aparecer como participante |
| `EstudanteProjeto` | `(EstudanteId, ProjetoId)` | `EstudanteId` → `Estudante`; `ProjetoId` → `Projeto` | N:N; trigger impede remover o último projeto, exceto na exclusão completa marcada pelo serviço |
| `Orientacao` | `OrientacaoId INT IDENTITY` | `EstudanteId` → `Estudante`; `OrientadorId` → `Pesquisador` | `Atual BIT`; `UNIQUE (EstudanteId, OrientadorId)`; índice único filtrado `(EstudanteId) WHERE Atual = 1` |
| `Coorientacao` | `CoorientacaoId INT IDENTITY` | `EstudanteId` → `Estudante`; `PesquisadorId` → `Pesquisador` (opcional) | `NomeExterno` opcional; CHECK exatamente um dos dois; interno deve ser pesquisador publicado; índices únicos filtrados por estudante/pesquisador e estudante/nome |
| `Publicacao` | `PublicacaoId INT IDENTITY` | — | Título, veículo, `Ano SMALLINT` CHECK 1900–2100, `LinkAcesso` http/https |
| `PublicacaoAutor` | `(PublicacaoId, MembroId)` | `PublicacaoId` → `Publicacao`; `MembroId` → `Membro` | N:N; `UNIQUE (MembroId, PublicacaoId)` para a FK composta dos destaques; ao menos um autor validado no serviço |
| `DestaquePublicacao` | `(MembroId, PublicacaoId)` | `(MembroId, PublicacaoId)` → `PublicacaoAutor` | Garante que o destaque é de autoria do membro; trigger controla máximo 5 e exatamente 5 quando `Publicado = 1` |
| `Financiamento` | `FinanciamentoId INT IDENTITY` | `ProjetoId` → `Projeto` | `Fonte` obrigatória; `Valor DECIMAL(18,2)` CHECK `> 0`; ausência = nenhuma linha |

## 3. Relações N:N

- `PublicacaoAutor`: membro ↔ publicação.
- `DestaquePublicacao`: membro ↔ publicação, com autoria obrigatória e regra de cinco.
- `ParticipacaoProjeto`: pesquisador ↔ projeto.
- `EstudanteProjeto`: estudante ↔ projeto.

## 4. Estado do membro e cinco destaques

- `Publicado = 0`: **registro em preparação**. Pode ter de 0 a 5 destaques, pode ser autor de publicações e não aparece no diretório ou nos perfis públicos.
- `Publicado = 1`: **perfil público válido**. Exige exatamente 5 destaques, todos de publicações do próprio membro, e os requisitos acadêmicos do tipo.
- O membro pode ser criado antes das publicações. A ordem é: `Membro` → `Publicacao`/`PublicacaoAutor` → `DestaquePublicacao` → publicar.
- O estado `Publicado` é interno e controla apenas a visibilidade/completude do perfil. Ele não substitui as regras acadêmicas: um estudante em preparação também precisa de projeto e orientação válidos.
- O diretório, os perfis, os orientandos e os projetos públicos filtram membros publicados; o relatório de destaques também exige `Publicado = 1`. Os relatórios financeiros são internos e incluem pesquisadores em preparação, identificando esse estado. O cadastro interno mostra todos. Isso evita links para perfis em preparação sem tornar inválida a relação acadêmica.
- Pesquisadores usados como coordenador, participante, orientador ou coorientador interno devem estar publicados; o serviço valida na inclusão e bloqueia a despublicação definitiva enquanto houver vínculos, para não deixar links públicos quebrados. A edição de destaques usa despublicação temporária na mesma transação e republica antes do commit.
- Não há fluxo de aprovação, fila ou múltiplos estados. Há apenas “em preparação” e “publicado”.
- Os cinco destaques são um conjunto sem ordem; a exibição pode ser ordenada por ano e título.

## 5. Regras de exclusão e cascata

- As FKs de projeto, publicação, financiamento e as referências a pesquisador usam `NO ACTION`; o serviço bloqueia a exclusão com mensagem quando há dependências.
- `Membro` → `Pesquisador`/`Estudante` e `Estudante` → `EstudanteProjeto`, `Orientacao` e `Coorientacao` usam exclusão em cascata **somente** para permitir a exclusão completa e explícita do estudante e do subtipo.
- A exclusão completa do estudante remove o membro e o subtipo na mesma transação. O serviço marca `Estudante.EmExclusao = 1` para o estudante exato; o trigger de “último projeto” permite a remoção do último vínculo somente para essa linha marcada. A marcação não é visibilidade nem um bypass genérico: ela existe apenas na transação de exclusão completa e o estudante é removido antes do commit. Rollback desfaz a marcação.
- O schema garante que a remoção isolada do último projeto é bloqueada e que a exceção é restrita ao estudante marcado. A garantia de que a operação só é confirmada com o estudante removido é transacional e pertence ao serviço; o schema não consegue prever se o estudante será excluído depois da remoção do vínculo.
- A exclusão do estudante é bloqueada enquanto houver autoria ou destaques. O usuário deve limpar os destaques na tela de destaques e remover/reatribuir a autoria na publicação; a remoção de uma autoria que ainda é destaque é bloqueada. Sem essas relações, o serviço marca `EmExclusao`, remove os vínculos próprios de projeto/orientação/coorientação e exclui o membro na mesma transação.
- Não há cascata de `Projeto` para participantes, estudantes ou financiamentos, nem de `Publicacao` para autores ou destaques.

## 6. Views e consultas de relatório

- `vw_ProjetoTotal`: `ProjetoId`, `SUM(Financiamento.Valor)`. Sem financiamento, o total é `NULL`, não zero.
- `vw_ProjetoPesquisadores`: união distinta de coordenador e participantes, com o papel de cada um.
- `vw_ProjetoEstudantes`: estudantes vinculados ao projeto.
- `vw_MembroDestaques`: membro, publicação, título, veículo, ano e link; usada no perfil e no relatório.
- `vw_Orientandos`: orientador, estudante e indicação atual/passado.
- A verba por pesquisador não tem view própria: o relatório agrega `vw_ProjetoTotal` por `Projeto.CoordenadorId` e usa `Membro` para incluir pesquisadores sem projeto. Não há soma por participação nem rateio.

A leitura pública do B4 aplica `Publicado = 1` explicitamente em todas as relações. Como `Projeto` não possui coluna `Publicado`, um projeto é considerado público quando seu coordenador está publicado; participantes, estudantes e orientadores também precisam estar publicados. A consulta de projeto usa `dbo.Projeto` para obter a descrição e `vw_ProjetoTotal` para o total financiado e a flag do coordenador, pois a view não expõe a descrição. Nenhum script SQL precisou ser alterado para essa compatibilidade.

O B5 complementa essa regra sem criar uma visibilidade paralela: despublicar um pesquisador que coordena ou participa de projeto, orienta estudante ou é coorientador interno é bloqueado com mensagem. Assim, projetos públicos não desaparecem por consequência silenciosa de ocultar um membro. A transferência de coordenação/participação e qualquer decisão explícita de visibilidade de projeto ficam para o B6. Estudantes e técnicos podem voltar à preparação; isso oculta o perfil, mas não apaga projetos ou publicações.

A cadeia de conexão não usa `MultipleActiveResultSets`: as consultas encerram cada leitor antes de abrir o próximo comando. As operações de escrita compartilham conexão e transação, mas executam comandos sequencialmente.

O B6 usa `ParticipacaoProjeto` para os demais pesquisadores e mantém o coordenador apenas em `Projeto.CoordenadorId`. A troca de coordenador é uma operação explícita: a participação do novo coordenador é removida antes da atualização, o coordenador anterior só entra como participante se essa opção for marcada e os demais participantes são sincronizados depois. O total financiado continua vindo de `vw_ProjetoTotal` ou da soma dos registros de `Financiamento`, sem junção com participantes/estudantes. A página pública de projeto exibe os financiamentos individuais e o total.

O B7 reutiliza `vw_ProjetoTotal` para o total por projeto e soma diretamente `Financiamento` para o total geral/filtrado, sempre sem joins com equipes. Os destaques usam `DestaquePublicacao`/`Publicacao` com filtro explícito de `Membro.Publicado`; a listagem de membros é leve e não carrega os cinco artigos de todos os perfis. A verba por pesquisador usa a coordenação atual (`Projeto.CoordenadorId`) e `vw_ProjetoTotal`, sem rateio, sem histórico e sem filtro público.

## 7. Seed previsto

Derivado da Parte 1, fictício:

- 7 membros: Ana, Bruno e Carla (pesquisadores); Diego, Elisa e Felipe (estudantes); Helena (técnica).
- 35 publicações, 35 vínculos de autoria e 35 destaques (5 por membro).
- 3 projetos: 101 e 102 em andamento; 103 concluído.
- Coordenadores: Ana (101), Bruno (102), Carla (103).
- Participantes: Bruno no 101; Carla no 102; nenhum no 103. A view `vw_ProjetoPesquisadores` reproduz a leitura da Parte 1: 101 = Ana/Bruno; 102 = Bruno/Carla; 103 = Carla.
- Estudantes: Diego em 101 e 102; Elisa em 102; Felipe em 103.
- Orientações: Ana–Diego atual; Ana–Felipe passada; Bruno–Elisa atual.
- Coorientações: Patrícia externa (Diego); Carla interna (Elisa); Otávio externo (Elisa).
- Financiamentos: 101 = R$ 120.000,00; 102 = R$ 85.000,00; 103 sem financiamento.
- O seed só será aplicado em banco novo e não será reaplicado na inicialização da aplicação.

## 8. Relatórios

- **Verba por projeto:** total calculado por `vw_ProjetoTotal`; projeto sem financiamento mostra “Sem financiamento informado”.
- **Verba por pesquisador:** soma dos financiamentos dos projetos atualmente coordenados pelo pesquisador, incluindo projetos concluídos. Participação sem coordenação não atribui valor, não há rateio e a troca de coordenação transfere o total do projeto. A seção da tela se chama “Verba captada em projetos sob sua coordenação”.
- **Cinco destaques:** lista agrupada por membro, com cinco linhas por perfil publicado.
- **Formatação:** `DECIMAL(18,2)` no banco, `decimal` no C# e `pt-BR` com duas casas. Não usar `double` nem converter ausência em `R$ 0,00`.
- **Agregação:** somar financiamentos por projeto antes de juntar com participantes ou autores, para não multiplicar valores.
