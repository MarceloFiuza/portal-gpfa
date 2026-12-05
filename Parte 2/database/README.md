# Banco da Parte 2 — criação e schema

Esta pasta contém a criação segura do banco, o schema, as views, o seed fictício e a conferência de integridade. Ainda **não** há procedures de CRUD: o CRUD é feito por comandos parametrizados nos repositórios. A aplicação possui repositórios de leitura ADO.NET (B4) e repositórios/serviços de escrita para membros, publicações, autoria, destaques, projetos, coordenação, participação, estudantes e financiamentos (B5/B6); os relatórios (B7) reutilizam as views e consultas de leitura. A conexão fica em `../PortalGpfa.Web/Web.config`; as consultas públicas aplicam `Publicado` explicitamente.

## Requisitos

- Windows com SQL Server 2012 ou superior, ou LocalDB atual (2019/2022).
- `sqlcmd` disponível no PATH.
- Banco novo e exclusivo, com nome `GPFA_Portal_Parte2` ou no padrão `GPFA_Portal_Parte2_<sufixo>`.
- Nenhuma credencial deve ser gravada nos scripts. O exemplo usa LocalDB com autenticação integrada.

## Arquivos

| Arquivo | Função |
|---|---|
| `00-create-database.sql` | Cria somente um banco novo e exclusivo; para se o banco já existir |
| `01-schema.sql` | Cria tabelas, constraints, índices e triggers; para se o banco não estiver vazio |
| `02-views.sql` | Cria as views de leitura pública e de manutenção |
| `03-seed.sql` | Carga fictícia transacional, somente em banco preparado e sem dados da aplicação |
| `04-verificar-integridade.sql` | Conferência somente leitura de subtipos, vínculos, destaques, autores, coordenação, EmExclusao e finanças |
| `../scripts/Preparar-Bancos.ps1` | Prepara os quatro bancos novos, em ordem, com pré-voo, recusa de banco existente e log |
| `../tests/sql/01-schema-tests.sql` | Testes positivos e negativos em banco de teste, com transações independentes e rollback |
| `../tests/sql/02-fluxos-manutencao.sql` | Fluxos B5 de preparação/publicação, destaques, orientação, conclusão, projetos, exclusões e rollback; requer o seed no banco de teste |
| `../tests/sql/03-fluxos-projetos.sql` | Fluxos B6 de coordenação, participação, estudantes, financiamentos, exclusão de projeto e rollback; requer o seed no banco de teste |

Os scripts de teste são separados de propósito: eles nunca devem ser executados no banco de demonstração ou no banco de desenvolvimento.

## Ordem de execução

O roteiro único, com comandos completos e verificação manual, está em
`../docs/03-validacao-windows-b8.md` (seção C). A preparação recomendada é feita pelo
script `../scripts/Preparar-Bancos.ps1`, que usa quatro bancos novos:

| Banco | Scripts de preparação | Observação |
|---|---|---|
| `GPFA_Portal_Parte2_Demo` | `00`, `01`, `02`, `03`, `04` | Apontado pelo `Web.config` |
| `GPFA_Portal_Parte2_Test_B2A` | `00`, `01`, `01-schema-tests.sql` | Schema vazio, sem views/seed |
| `GPFA_Portal_Parte2_Test_B5` | `00`, `01`, `02`, `03`, `02-fluxos-manutencao.sql`, `03-fluxos-projetos.sql` | Testes de fluxo com seed |
| `GPFA_Portal_Parte2_Test_B6` | `00`, `01`, `02`, `03` | Apontado pelo `App.config` dos testes C# |

Os scripts `01` a `04` executam `USE [$(DbName)]` e conferem o destino. Use o mesmo
`DbName` em todos os passos de um mesmo banco. O script de preparação recusa bancos
existentes e grava a saída em `../logs/`; não execute os comandos manualmente em um
banco já criado.

## Regras de segurança

1. **Não execute** `00`, `01`, `02`, `03` ou `04` em um banco existente, de produção ou de outra aplicação. Para a demonstração, crie um banco novo e vazio.
2. O `00` interrompe se o banco já existir. O `01` interrompe se o banco não existir ou se houver qualquer objeto de usuário. O `02` interrompe se as views já existirem. O `03` interrompe se qualquer tabela da aplicação já tiver dados. O `04` é somente leitura.
3. Não há `DROP`, `TRUNCATE`, recriação, limpeza ou alteração automática de banco existente. O seed não usa `DELETE` nem substitui registros.
4. Use `-b` para interromper no primeiro erro. Os scripts também usam `:on error exit`; `01`, `02` e `03` usam `XACT_ABORT ON`.
5. Se `01`, `02` ou `03` falhar, a transação desfaz a carga. Use um **novo nome de banco** para tentar novamente; não reutilize o banco parcial.
6. Os scripts de teste abrem uma transação independente e fazem `ROLLBACK` em cada caso; eles não deixam dados de teste gravados e não dependem da continuidade de contadores `IDENTITY`.
7. O schema é criado com `XACT_ABORT ON`. A aplicação executa `SET XACT_ABORT ON` antes de abrir cada transação de escrita; os scripts de teste usam `XACT_ABORT OFF` apenas para capturar falhas esperadas e verificar `XACT_STATE()`.
8. Não há usuários, senhas, connection strings ou credenciais nos scripts.

## Garantias do banco

O schema garante, por constraints, índices e triggers:

- subtipo coerente: `Pesquisador`/`Estudante` só apontam para `Membro` do tipo correspondente;
- um único coordenador por projeto (`CoordenadorId NOT NULL` + FK);
- coordenador não registrado em `ParticipacaoProjeto`, nas duas direções;
- destaque somente de publicação da qual o membro é autor (FK composta);
- no máximo cinco destaques em preparação e exatamente cinco para publicar;
- remoção isolada do último projeto bloqueada;
- no máximo uma orientação atual por estudante (índice único filtrado);
- estudante concluído sem orientação atual e conclusão bloqueada enquanto houver orientação atual;
- coorientação interna **ou** externa, sem mistura, com unicidade por estudante;
- financiamento com valor decimal positivo;
- chaves, tipos, nulabilidade, tamanhos e checks de texto/URL/ano.

## O que depende do serviço

A leitura pública do B4 já verifica `Publicado` nas consultas. As garantias abaixo continuam dependendo da validação transacional dos serviços de escrita:

- existência de pelo menos um autor por publicação;
- existência de pelo menos um projeto no momento da criação do estudante;
- exatamente uma orientação atual para estudante ativo (o banco garante no máximo uma; o serviço garante a existência);
- presença do subtipo `Pesquisador`/`Estudante` para todo membro `P`/`E` e imutabilidade do tipo após a criação;
- referências públicas a pesquisadores publicados;
- exclusão completa do estudante: só é permitida quando não há autoria nem destaques; o marcador `Estudante.EmExclusao` só é usado nessa operação, o serviço remove os vínculos próprios de projeto/orientação/coorientação e exclui o estudante antes do commit, sem confirmar a operação deixando-o existente sem projeto;
- exclusão de publicações/autores com vínculos;
- troca de coordenador: a operação explícita deve remover a participação antes de atualizar o coordenador;
- troca de orientador: o serviço encerra a atual e reutiliza/insere a nova linha na mesma transação.

### Marcador `EmExclusao`

`Estudante.EmExclusao` é um marcador interno, não uma visibilidade. Ele existe para permitir que a exclusão completa remova o último vínculo de projeto sem um bypass genérico de sessão.

- O serviço marca **somente o estudante exato** dentro da transação de exclusão completa.
- O trigger de último projeto permite a remoção apenas quando `EmExclusao = 1`; na remoção isolada, o valor é `0` e o trigger bloqueia.
- O serviço deve excluir o estudante (e o membro) antes do commit. Se a transação falhar, o rollback desfaz a marcação.
- O schema não consegue provar que o estudante será excluído depois; essa garantia é do serviço.
- O campo não é usado para esconder estudantes nem para liberar outros vínculos.

## Views (02)

| View | Granularidade | Uso |
|---|---|---|
| `vw_ProjetoTotal` | Uma linha por projeto | `TotalFinanciado` é `NULL` quando não há financiamento; `QuantidadeFinanciamentos` é 0 |
| `vw_ProjetoPesquisadores` | Uma linha por projeto/pesquisador | Coordenador uma vez; participante que fosse o coordenador é excluído pela view |
| `vw_EstudanteProjeto` | Uma linha por vínculo estudante/projeto | Estudante com dois projetos aparece duas vezes |
| `vw_MembroDestaques` | Uma linha por membro/publicação destacada | Um publicado tem cinco linhas; coautoria pode repetir a publicação em outro membro |
| `vw_Orientandos` | Uma linha por vínculo de orientação/coorientação | `TipoVinculo` distingue principal, interna e externa; `Atual` é 1/0 na principal e `NULL` na coorientação |

As views **não filtram** `Publicado`. A leitura pública deve aplicar `Publicado = 1` explicitamente; a manutenção usa a mesma view sem esse filtro. O coorientador externo aparece com `PesquisadorId NULL` e `NomeExterno`. Não existe view de verba por pesquisador: o relatório agrega `vw_ProjetoTotal` por `Projeto.CoordenadorId`, sem rateio e sem filtro público.

## Carga fictícia (03)

Derivada da carga real da Parte 1:

- 7 membros: Ana, Bruno e Carla (pesquisadores); Diego, Elisa e Felipe (estudantes); Helena (técnica);
- 35 publicações, 35 autorias e 35 destaques, cinco por membro;
- projetos 101 e 102 em andamento; 103 concluído;
- coordenação 101 = Ana, 102 = Bruno, 103 = Carla;
- participantes: Bruno no 101, Carla no 102;
- estudantes: Diego em 101/102, Elisa em 102, Felipe em 103;
- orientações: Ana–Diego atual, Ana–Felipe passada, Bruno–Elisa atual;
- coorientações: Patrícia externa (Diego), Carla interna (Elisa), Otávio externo (Elisa);
- financiamentos: 101 = R$ 120.000,00; 102 = R$ 85.000,00; 103 sem linha.

Os IDs 1–7 e 101–103 são fixados com `IDENTITY_INSERT` para preservar as URLs de perfil/projeto da Parte 1. O seed não depende de contadores `IDENTITY` restaurados por rollback. A fonte dos financiamentos é fictícia, pois a Parte 1 guarda apenas o valor. Pesquisadores e técnica são publicados antes dos projetos; os estudantes são publicados somente depois de receberem projeto e orientação. O seed exige banco preparado e todas as tabelas vazias, é transacional e não roda automaticamente.

## Conferência (04)

O `04-verificar-integridade.sql` é somente leitura e verifica subtipos, estudantes sem projeto/orientação, perfis publicados com quantidade diferente de cinco, publicações sem autores, destaques sem autoria, coordenador em participação, `EmExclusao` persistido, coorientação inválida, financiamento não positivo, totais por projeto, total global, possíveis repetições de financiamento e divergência entre view e soma direta. As consultas 1 a 10 e 14 são de integridade e devem retornar zero linhas; as consultas 11 a 13 são informativas e a 13 lista repetições permitidas pela regra atual. O script não calcula verba por pesquisador; esse total é derivado pelo relatório a partir da coordenação atual.

## Testes SQL

O arquivo `../tests/sql/01-schema-tests.sql` deve ser executado somente em banco de teste cujo nome comece com `GPFA_Portal_Parte2_Test`. Ele cobre:

- sequência de inicialização: pesquisador em preparação → publicações/autoria → cinco destaques → publicação → projeto → estudante com projeto e orientação;
- subtipo incompatível;
- destaque de não autor;
- publicação com quatro ou seis destaques;
- substituição válida dos cinco destaques;
- remoção do último projeto e operação com múltiplos vínculos;
- exclusão completa de estudante sem publicações;
- segunda orientação atual e conclusão com orientação ativa;
- coordenação duplicada na participação e na troca de coordenador;
- financiamento zero/negativo e positivo;
- coorientação interna/externa inválida;
- operações com múltiplas linhas nos triggers.

Cada caso abre uma **transação independente**, executa `#SetupBase`, aplica a operação e faz `ROLLBACK`. O teste não depende de uma transação continuar utilizável depois de um erro: ele verifica `XACT_STATE()` e `@@TRANCOUNT`; se o erro invalidar a transação, o rollback é feito e o próximo caso começa do zero. Os casos negativos confirmam o número esperado do erro (547, 2601 ou 50001–50004); qualquer outro erro é registrado como falha, não como aprovação.

O teste usa procedimentos temporários `#SetupBase` e `#TestarNegativo` e uma tabela temporária de resultados. Os IDs do cenário-base (membros, publicações e projetos) são explícitos; o teste **não** pressupõe que `ROLLBACK` restaure contadores `IDENTITY`. A ausência de registros e a integridade são avaliadas a cada caso. O teste não executa `COMMIT`.

**Situação da execução:** não há SQL Server/LocalDB disponível neste ambiente Linux. Os testes foram escritos e revisados estaticamente, mas a execução permanece pendente em Windows com banco isolado. A revisão estática não é aprovação de funcionamento. Os scripts `02-fluxos-manutencao.sql` e `03-fluxos-projetos.sql` cobrem fluxos de banco e não substituem os testes dos serviços C# nem das páginas no IIS Express.

## Registro desta tentativa de validação

- **Data:** 02/12/2026.
- **Ambiente:** Ubuntu 24.04.5 LTS; .NET SDK 10.0.115; Node.js 22.23.3.
- **Componente ausente:** SQL Server/LocalDB, `sqlcmd`/`sqllocaldb`, driver ODBC/TDS e porta 1433 acessível.
- **Destinos previstos:** `GPFA_Portal_Parte2_Demo`, `GPFA_Portal_Parte2_Test_B2A`, `GPFA_Portal_Parte2_Test_B5` e `GPFA_Portal_Parte2_Test_B6`.
- **Estado:** nenhum banco foi criado, nenhum script foi executado e nenhum resultado SQL foi obtido. A validação permanece pendente no Windows.

O pré-voo, a ordem exata, os logs e a recusa de bancos existentes estão no guia único `../docs/03-validacao-windows-b8.md` e no script `../scripts/Preparar-Bancos.ps1`. Não execute a preparação em bancos já existentes.

## Registro da revisão final

- **Data:** 05/12/2026.
- **Ambiente:** Ubuntu 24.04.5 LTS, sem SQL Server/LocalDB, `sqlcmd` ou IIS Express.
- **Feito:** revisão estática dos scripts SQL, recompilação C# isolada do projeto Web e dos testes contra referências 4.8.1, conferência dos XMLs, do `.sln`, das referências ASPX/designer e dos recursos locais.
- **Não feito:** nenhum banco foi criado, nenhum script SQL foi executado e nenhum teste SQL ou C# foi executado. A execução e a validação Web Forms continuam pendentes no Windows.
