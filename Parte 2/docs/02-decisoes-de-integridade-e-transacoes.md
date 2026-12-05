# Decisões de integridade e transações

Documento de decisões. O schema B2A está implementado em `../database/01-schema.sql`, com views, seed e conferência em `02` a `04`; nenhum script SQL foi executado neste ambiente. O B4 implementou a leitura pública por ADO.NET; o B5 implementou a manutenção de membros, publicações, autoria e destaques; o B6 implementou projetos, coordenação, participação, estudantes e financiamentos; o B7 implementou os relatórios de financiamento por projeto, verba por pesquisador e destaques. A regra de verba por pesquisador é uma decisão do grupo para interpretar o enunciado, registrada na seção B7.

## A. Cadastro de membro e publicações

O problema é de ordem, não de aprovação: o membro precisa existir para ser autor, e a publicação precisa existir para virar destaque. A solução é separar **registro em preparação** de **perfil público válido**.

### Fluxo

1. **Criar o membro em preparação** (`Publicado = 0`) com dados comuns e o subtipo (`Pesquisador` ou `Estudante`; técnico é apenas `TipoMembro = 'T'`).
   - Para estudante, os vínculos acadêmicos mínimos são criados na mesma transação: pelo menos um projeto e a orientação coerente com a situação.
   - O membro ainda não aparece no diretório público.
2. **Criar as publicações** com `Publicacao` + `PublicacaoAutor`, referenciando membros existentes. Um membro em preparação pode ser autor.
3. **Selecionar cinco publicações do próprio membro** e gravar os cinco `DestaquePublicacao`. Enquanto o membro está em preparação, são permitidos de 0 a 5 destaques.
4. **Publicar** (`Publicado = 1`): validar exatamente cinco destaques, todos de autoria do membro, e os requisitos acadêmicos do tipo. A atualização é transacional.
5. **Perfil público** somente é lido quando `Publicado = 1`.

### Consequências

- Não há dependência circular: `Membro` → `PublicacaoAutor` → `DestaquePublicacao` → publicar.
- Não há sistema de aprovação, fila ou estados intermediários de publicação. Há apenas “em preparação” e “publicado”.
- O membro em preparação não aparece nas consultas públicas: diretório, perfis, orientandos e projetos filtram `Publicado = 1`; o relatório de destaques também exige perfil publicado. Os relatórios financeiros são internos e incluem todos os pesquisadores, identificando os que estão em preparação. O cadastro interno mostra todos. O vínculo interno com um estudante em preparação permanece válido.
- A preparação não serve para esconder relações acadêmicas inválidas: um estudante em preparação também precisa de projeto e orientação válidos.
- Coordenador, participante, orientador e coorientador interno só podem ser pesquisadores publicados. Despublicar definitivamente um pesquisador referenciado é bloqueado. A despublicação usada na troca de destaques é temporária, dentro da transação, e termina com a republicação.
- O seed cria os membros em preparação, cadastra as 35 publicações/autores, grava os 35 destaques e publica os 7 membros.

## B. Integridade de estudantes

### Criação

Em uma única transação:

1. inserir `Membro` com `TipoMembro = 'E'` e `Publicado = 0`;
2. inserir `Estudante` com nível, situação e bolsa;
3. inserir pelo menos um `EstudanteProjeto`;
4. inserir a orientação:
   - estudante ativo: exatamente uma orientação atual;
   - estudante concluído: nenhuma atual, com histórico passado;
5. inserir coorientadores, se houver;
6. confirmar a transação.

Se qualquer etapa falhar, nada é gravado. Não existe estudante aceito sem projeto ou sem orientação válida.

### Substituição do último projeto

A operação explícita `SubstituirProjetoDoEstudante` executa, na mesma transação:

1. validar o estudante, o projeto antigo e o novo;
2. **inserir primeiro** o novo vínculo;
3. **excluir depois** o vínculo antigo.

O trigger de proteção vê pelo menos um projeto após a exclusão e permite a operação. Nunca há um instante com zero projetos.

### Remoção de vínculo

- Se o estudante tem mais de um projeto, a remoção é permitida; o trigger confirma que resta pelo menos um.
- Se for o último projeto, a remoção direta é bloqueada com mensagem. O usuário deve substituir o projeto ou excluir o estudante por completo.
- Não se usa um campo “oculto” para simular estudante sem projeto.

### Exclusão de estudante sem autoria ou destaques

A operação explícita `MembroServico.Excluir` é transacional e só é permitida quando o estudante não tem autoria nem destaques:

1. validar que não há autoria nem destaque para o estudante; se houver destaque, o usuário deve limpá-lo na tela de destaques; se houver autoria, deve removê-la ou reatribuí-la na publicação (a remoção de autoria que ainda é destaque é bloqueada);
2. marcar `Estudante.EmExclusao = 1` somente para o estudante exato;
3. excluir as relações `EstudanteProjeto`, `Orientacao` e `Coorientacao` do estudante;
4. excluir o registro de `Membro` (e o subtipo `Estudante`);
5. confirmar a transação. Em caso de erro, o rollback desfaz a marcação.

O trigger de “último projeto” verifica se o estudante ainda existe e se `EmExclusao = 0`. Na remoção isolada, o trigger bloqueia. Na exclusão completa, a marcação permite a remoção do último vínculo; o serviço deve excluir o estudante antes do commit, e essa garantia é transacional, não do trigger. A marcação é restrita à linha do estudante e não é usada para esconder registros nem para liberar outros vínculos.

### Troca de orientador

Na mesma transação:

1. validar o novo orientador como pesquisador publicado;
2. encerrar a orientação atual (`Atual = 0`);
3. se o novo orientador já tiver uma linha histórica com o estudante, reativá-la (`Atual = 1`); caso contrário, inserir uma nova linha;
4. confirmar.

A linha histórica é reutilizada para não violar o `UNIQUE (EstudanteId, OrientadorId)` e para preservar o histórico. O índice único filtrado garante no máximo uma orientação atual.

### Conclusão

Ao concluir um estudante, a mesma transação encerra a orientação atual (`Atual = 0`) e altera `Situacao` para `Concluido`. O histórico passado permanece. O estudante concluído não pode ter orientação atual.

## C. Subtipos de membro

- `Membro.TipoMembro` é `P`, `E` ou `T`.
- `Pesquisador` e `Estudante` têm `MembroId` como PK/FK e uma coluna `TipoMembro` com CHECK fixo (`P` ou `E`).
- A FK é composta: `(MembroId, TipoMembro)` referencia `Membro(MembroId, TipoMembro)`.
- Isso impede que uma linha de `Pesquisador` aponte para um membro do tipo `E` ou `T`, e vice-versa.
- O fluxo da aplicação cria `Membro` e o subtipo na mesma transação. Uma falha no subtipo desfaz o membro.
- `Tecnico` não tem subtipo; é identificado por `TipoMembro = 'T'`.
- O tipo é imutável depois da criação. Não há promoção automática de estudante para pesquisador; se isso for necessário no futuro, será uma operação explícita de migração, fora deste escopo.
- A consulta de integridade verifica membros `P`/`E` sem o subtipo correspondente. O fluxo da aplicação nunca produz esse estado; a verificação cobre inserções manuais.

## D. Coordenação de projeto

- `Projeto.CoordenadorId` é NOT NULL e referencia `Pesquisador`.
- `ParticipacaoProjeto` registra os demais pesquisadores; o coordenador não é duplicado nessa tabela.
- A troca de coordenador é uma **operação explícita**, não um simples campo alterado silenciosamente.

### Operação “Trocar coordenador”

A tela mostra:

- novo coordenador (pesquisador publicado);
- se o novo coordenador já é participante: uma confirmação explícita **“Remover [nome] da lista de participantes”**;
- opção explícita **“Incluir o coordenador anterior como participante”** (desmarcada por padrão);
- resumo das contagens de pesquisadores antes e depois da operação.

Na mesma transação:

1. validar o novo coordenador como pesquisador publicado;
2. se o novo coordenador for participante e a remoção não tiver sido confirmada, bloquear com mensagem;
3. excluir a participação do novo coordenador, quando confirmada;
4. atualizar `Projeto.CoordenadorId`;
5. inserir o coordenador anterior em `ParticipacaoProjeto`, se a opção tiver sido marcada;
6. validar que o coordenador não aparece em `ParticipacaoProjeto`;
7. confirmar.

Não há remoção ou inclusão silenciosa. Um trigger em `Projeto` também bloqueia a troca direta de coordenador para um pesquisador que ainda esteja em `ParticipacaoProjeto`; a operação explícita remove a participação antes. A view `vw_ProjetoPesquisadores` une coordenador e participantes com eliminação de duplicidade; as contagens exibidas vêm dessa view.

## E. Publicações e destaques

### Criar publicação

Em uma transação:

1. inserir `Publicacao`;
2. inserir pelo menos um `PublicacaoAutor`;
3. confirmar.

Os autores podem ser membros em preparação. A publicação não tem página pública própria; ela aparece apenas nos cinco destaques de um membro publicado.

### Substituir os cinco destaques

A operação `SubstituirDestaques` recebe exatamente cinco publicações distintas:

1. validar que o membro existe;
2. validar que as cinco publicações são distintas e têm o membro como autor;
3. se o membro estiver publicado, definir `Publicado = 0` dentro da transação;
4. excluir os destaques atuais (o trigger permite porque o membro está em preparação);
5. inserir os cinco novos destaques;
6. definir `Publicado = 1` (o trigger valida exatamente cinco);
7. confirmar ou desfazer a transação.

A troca é atômica: uma leitura pública concorrente vê o conjunto anterior ou o novo, nunca 0–4 destaques em um perfil publicado. Não há campo de ordem: os cinco são um conjunto.

### Alterar autoria

- Incluir autor é permitido, desde que o membro exista.
- Remover um autor que possui destaque daquela publicação é **bloqueado** com mensagem clara: primeiro o membro deve substituir o destaque.
- Remover um autor sem destaque é permitido.
- A publicação não pode ficar sem autores; a última autoria é bloqueada.
- Excluir uma publicação que está destacada é bloqueado; primeiro os destaques devem ser substituídos.
- A FK composta `DestaquePublicacao → PublicacaoAutor` é a garantia final do banco. O serviço impede a sequência inválida antes de chegar a uma violação de constraint.

## F. Transações e camadas

No B4, cada consulta de leitura abre e descarta sua própria `SqlConnection`; não há transação de leitura nem estado de dados na Session. No B5, as operações de escrita usam um `ContextoBanco` simples na camada `Dados`:

- abre **uma** `SqlConnection` por caso de uso;
- inicia **uma** `SqlTransaction` quando a operação altera mais de uma tabela;
- expõe `Commit`, `Rollback` e `Dispose`;
- os repositórios recebem o contexto e usam a mesma conexão/transação;
- nenhum repositório abre, confirma ou desfaz transação por conta própria;
- não há `TransactionScope`, transações aninhadas ou conexões independentes para partes da mesma operação;
- a conexão de escrita executa `SET XACT_ABORT ON` antes de abrir a transação; o script de testes usa `XACT_ABORT OFF` apenas para capturar falhas esperadas com savepoints.

Fluxo típico de escrita:

```text
Página → Serviço (um caso de uso)
          → ContextoBanco (uma conexão + uma transação)
             → Repositório A (mesma conexão/transação)
             → Repositório B (mesma conexão/transação)
          → Commit ou Rollback
```

A leitura pública do B4 usa `ConsultasPortal`, sem transação de escrita. O B5 adiciona `MembroServico` (membros, vínculos, destaques e exclusões) e `PublicacaoServico` (publicação e autoria), ambos usando `ContextoBanco` e `ExecucaoTransacao`. Para as etapas seguintes, os serviços de escrita são:

- `MembroServico`: cobre criar, editar dados, publicar/despublicar, substituir destaques, definir orientação, adicionar/remover coorientador e excluir.
- `ProjetoServico`: cobre criar, editar, trocar coordenador, adicionar/remover participante, adicionar/remover estudante e adicionar/editar/remover financiamento; excluir é bloqueado enquanto houver vínculos.
- `PublicacaoServico`: cobre criar, alterar autores e excluir.
- `RelatorioConsultas` e `ManutencaoConsultas`: consultas de leitura; sem transação de escrita.

As páginas chamam um método de serviço por operação. O code-behind não abre conexão, não executa SQL e não decide regra acadêmica. Erros de `SqlException` são traduzidos na camada de dados/aplicação; a página mostra mensagem amigável e o rollback é garantido.

### B5 — despublicação e exclusão

- **Despublicar pesquisador:** bloqueado se houver coordenação de projeto, participação em projeto, orientação (atual ou histórica) ou coorientação interna. A mensagem orienta a transferir/encerrar os vínculos. Isso evita que um projeto público desapareça porque seu coordenador foi ocultado.
- **Despublicar estudante ou técnico:** permitido; o perfil deixa de ser público, mas projetos, publicações e autoria permanecem. Estudantes continuam com os vínculos acadêmicos exigidos.
- **Excluir pesquisador/técnico:** bloqueado se houver qualquer vínculo (projeto, participação, orientação, coorientação, autoria ou destaque). Não há cascata de projetos, publicações ou históricos.
- **Limpar destaques:** a tela de destaques pode remover as escolhas; se o membro estava publicado, ele volta à preparação. Pesquisador publicado com vínculos públicos não pode ser ocultado por essa operação, pois projetos/orientações não devem desaparecer silenciosamente.
- **Excluir estudante:** bloqueado se houver autoria ou destaques. Os destaques podem ser limpos antes; a autoria deve ser reatribuída/removida em publicação. Sem esses vínculos, a operação marca `EmExclusao` apenas no estudante, remove suas próprias relações de projeto/orientação/coorientação e exclui o membro na mesma transação; rollback desfaz a marcação.
- **Substituir destaques:** se o membro estiver publicado, a operação o coloca em preparação dentro da transação, troca os cinco destaques e o republica antes do commit. A troca é atômica para leitores concorrentes.
- **Remover autoria destacada:** bloqueado no serviço, com a FK composta como garantia final.
- **Excluir publicação destacada:** bloqueado no serviço e pela FK; os destaques não são apagados silenciosamente.

### B6 — projetos, coordenação, estudantes e financiamentos

- **Coordenação:** exatamente um coordenador pesquisador publicado. O coordenador não é gravado em `ParticipacaoProjeto`. Se a troca for para um participante, o serviço exige `RemoverNovoCoordenadorDaParticipacao` e remove a participação **antes** de atualizar `CoordenadorId`. O coordenador anterior só é inserido como participante após a atualização e somente se `IncluirCoordenadorAnteriorComoParticipante` estiver marcado. Os demais participantes são sincronizados depois.
- **Participantes:** todos precisam ser pesquisadores publicados; a lista é validada no servidor. A view pública não duplica o coordenador.
- **Estudantes:** a lista do projeto reutiliza `VinculoRepositorio` e o trigger de último projeto. Antes de remover, o serviço conta os projetos do estudante; se for o último, bloqueia. Inserções acontecem antes das remoções. Remover o vínculo não exclui estudante nem orientação.
- **Exclusão de projeto:** bloqueada se houver participantes, estudantes ou financiamentos; a mensagem lista os tipos de vínculo.
- **Financiamentos:** fonte e valor positivo, `DECIMAL(18,2)`, entrada pt-BR, máximo de duas casas e limite de 16 dígitos inteiros. Valores com mais casas são rejeitados, não arredondados. Não há unicidade por fonte/valor; registros iguais são permitidos.
- **Total:** calculado por `vw_ProjetoTotal` ou pela soma dos financiamentos; não é multiplicado por joins de participantes/estudantes. Ausência é `NULL`/“Sem financiamento informado”.
- **Integração pública:** `ProjetoDetalhe.aspx` lista financiamentos e total; `Projetos.aspx`, `Default.aspx` e perfis usam as consultas públicas existentes.

### B7 — relatórios

- **Financiamento por projeto:** usa a leitura de manutenção já existente, que traz projeto, situação, coordenador, quantidade de financiamentos e total por projeto. O total geral é `SUM(Financiamento.Valor)` sobre todos os projetos; o total filtrado é `SUM` restrito à situação. Nenhum dos dois se junta a participantes/estudantes, evitando multiplicação.
- **Projetos sem financiamento:** aparecem na listagem com `TotalFinanciado` nulo e texto “Sem financiamento informado”.
- **Destaques:** a lista de seleção usa consulta leve de membros publicados, sem carregar os perfis completos. A consulta de destaques exige `Publicado = 1`; identificador de membro em preparação não retorna dados.
- **Inconsistência:** se um membro publicado tiver quantidade diferente de cinco destaques, o relatório exibe uma mensagem explícita e link para a tela de destaques do membro. Nenhum destaque é inventado ou ocultado silenciosamente.
- **Verba por pesquisador:** implementada conforme a decisão do grupo registrada abaixo.

### Decisão do grupo — verba por pesquisador

O PDF do trabalho exige “verba captada por projeto e por pesquisador”, mas não define como atribuir o valor ao pesquisador. Para esta implementação, o grupo adota, como interpretação do enunciado — e **não como definição do professor** — a seguinte regra:

> A verba de um pesquisador é a soma dos financiamentos dos projetos em que ele é o coordenador atualmente cadastrado.

Consequências:

- projetos em andamento e concluídos entram no cálculo;
- participação em projeto sem coordenação não atribui verba;
- não há rateio entre coordenador e participantes;
- cada financiamento entra uma única vez no total do coordenador do projeto;
- não há inferência de histórico de coordenação;
- uma transferência de coordenação transfere a atribuição do total do projeto para o novo coordenador;
- o valor representa a responsabilidade atual pelos projetos, não uma afirmação sobre quem pessoalmente captou os recursos.

O relatório usa `vw_ProjetoTotal`, que tem uma linha por projeto, para agregar por `Projeto.CoordenadorId`; não há junção com participantes, estudantes ou publicações que possa multiplicar financiamentos. O total não é gravado em tabela. Todos os pesquisadores cadastrados aparecem, inclusive os em preparação, e o mesmo filtro de situação de projeto do relatório de financiamento por projeto é aplicado aos dois relatórios.

A tela identifica a seção como **“Verba captada em projetos sob sua coordenação”** e explica que é a soma dos financiamentos dos projetos atualmente coordenados, incluindo os concluídos.

## Invariantes resumidas

| Invariante | Garantia |
|---|---|
| Membro publicado tem exatamente 5 destaques | Serviço + trigger de destaque/publicação |
| Destaque é de publicação do próprio membro | FK composta para `PublicacaoAutor` |
| Estudante tem ao menos um projeto | Serviço na criação; trigger na remoção do último, com exceção marcada para exclusão completa |
| Estudante ativo tem exatamente uma orientação atual | Serviço + índice único filtrado |
| Estudante concluído não tem orientação atual | Serviço + verificação de integridade |
| Projeto tem exatamente um coordenador pesquisador | FK NOT NULL + serviço |
| Coordenador não está em `ParticipacaoProjeto` | Serviço + trigger |
| Coorientação tem pesquisador interno **ou** nome externo | CHECK |
| Financiamento tem valor positivo | CHECK |
| Publicação tem ao menos um autor | Serviço |
| Ausência de financiamento não vira zero | `SUM` NULL + formatação na tela |
