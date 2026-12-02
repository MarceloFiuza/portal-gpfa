# Mapa de requisitos — Parte 1

Rastreabilidade entre o PDF, os requisitos documentados e as evidências da Parte 1.

| Exigência do PDF | Implementação | Evidência |
|---|---|---|
| Vitrine de membros com perfis individuais | `Membros.aspx`, `PerfilMembro.aspx` | Suíte E2E revisada; capturas históricas |
| Formação acadêmica, mini-bio, avatar ilustrativo e links Scholar/ORCID/Lattes | `Dominio/Membro.cs`, `PerfilMembro.aspx` | Perfil `id=1`; suíte E2E revisada |
| Pretensões de pesquisa atuais | `Membro.PretensoesPesquisa` | Perfil `id=1` |
| Exatamente cinco artigos por membro, com link http/https | `Membro` (construtor), `Artigo`, `EstadoPortal` | Harness revisado; suíte E2E revisada |
| Título, veículo, ano e DOI/link dos artigos | `Artigo.cs`, `PerfilMembro.aspx` | Perfis 1–7; harness |
| Projetos em andamento e concluídos | `Projetos.aspx`, `ProjetoDetalhe.aspx` | Suíte E2E revisada; capturas históricas |
| Verba captada por projeto | `Projeto.VerbaCaptada`, `ProjetoDetalhe.aspx` | Projetos 101/102 |
| Estudante vinculado a projeto | `EstadoPortal.ValidarVinculosEstudantesProjetos` | Harness |
| Situação acadêmica do estudante | `Estudante.Situacao`, `Rotulos.DescricaoMembro` | Diego/Elisa ativos; Felipe concluído |
| Bolsista de iniciação científica | `Estudante.BolsistaIniciacaoCientifica` | Diego no diretório e perfil `id=4` |
| Orientandos atuais e passados | `EstadoPortal.OrientandosAtuais/Passados` | Perfil `id=1`; harness |
| Coordenação única por projeto | `Projeto.Coordenador` + validação | Harness |
| Orientador principal ativo de pesquisador cadastrado | `VinculoOrientacao` + `EstadoPortal.ValidarOrientacoes` | Harness |
| Coorientadores múltiplos e externos | `Coorientador.Interno/Externo` | Perfis `id=4`/`id=5`; links internos |
| Web Forms: Master Page, controles de servidor, Data Binding | `Site.Master`, `Repeater`, `TextBox`, `Button`, `DropDownList` | Inspeção estática; execução pendente |
| Ciclo de vida, postback, ViewState e Session | `Default.aspx` (painel), `SessaoPortal` | Suíte E2E revisada; execução pendente |
| Dados em memória antes do banco | `EstadoPortal`, `CargaPortalFicticio`, Session InProc | Arquitetura; suíte E2E revisada |
| Interface limpa, usabilidade e responsividade | CSS local, paleta consolidada, quatro resoluções | Suíte E2E revisada; capturas históricas |
| Identificadores inválidos com mensagem amigável | `PerfilMembro.aspx.cs`, `ProjetoDetalhe.aspx.cs` | Suíte E2E revisada |
| Segurança de saída (XSS) e links http/https | `Literal Mode=Encode`, `<%#: %>`, `Urls.EhHttp` | Inspeção + suíte revisada |
| Dados fictícios identificados | Avisos nas páginas, README e LEIA-ME | Capturas e documentos |

## O que pertence à Parte 2

- Banco relacional SQL Server/LocalDB com PK/FK/CHECK/triggers.
- CRUD persistente, transações e tratamento de erros de FK.
- Autenticação, perfis e auditoria.
- Relatórios de financiamento por projeto/fonte/pesquisador.
- Testes de integração e E2E do sistema completo.

Esses itens são contexto separado, não foram implementados nem verificados nesta entrega da Parte 1.
