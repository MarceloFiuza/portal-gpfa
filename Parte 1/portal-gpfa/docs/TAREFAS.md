# Plano incremental — Parte 1

Legenda: `[ ]` pendente; `[x]` concluído com evidência. Implementação e validação são registradas separadamente.

## Evidência histórica de 01/12/2026

| Item | Resultado |
|---|---|
| Build no Windows | Registrado como aprovado — VS 2022 Community 17.14, MSBuild 17.14.60, .NET Framework 4.8. |
| Execução no IIS Express | Registrada em 01/12/2026; não reproduzida nesta revisão. |
| Domínio/aplicação | 105 verificações na evidência histórica. |
| E2E Playwright | 7 testes na evidência histórica. |
| Responsividade | Registrada em 1920×1080, 1366×768, 768×1024 e 390×844. |
| Correções | `CS0119`, CSS no `<head>`, designer dos novos controles, favicon e identidade visual. |

## Revisão de 02/12/2026

| Item | Resultado |
|---|---|
| Situação acadêmica | `Ativo`/`Concluido` adicionados; estudantes ativos exigem exatamente uma orientação atual. |
| Bolsista de iniciação científica | Condição separada do nível; Diego é bolsista de graduação. |
| Artigos | Link http/https obrigatório; 35 links de exemplo preservados. |
| Busca e mensagens | Saída codificada; filtros sem resultado diferenciados do diretório vazio. |
| Harness | 122 verificações aprovadas em cópia isolada com runtime .NET 10; alvo `net9.0` pendente. |
| Web Forms/E2E | Pendentes de build, IIS Express e execução em Windows. |

As seções abaixo são histórico do plano. Checkboxes de validação Windows continuam pendentes quando dependem do ambiente alvo; não equivalem a falha de implementação.

## T00 — Preparação e ambiente

- [x] Preparar a pasta de trabalho da Parte 1 sem inicializar Git nesta revisão.
- [x] Conferir instruções e estado real dos arquivos. Evidência: docs e código lidos; esta cópia não possui metadados Git para conferir branch ou commit.
- [x] Registrar a decisão técnica de 22/11/2026. Evidência: C# 7.3, .NET Framework 4.8, ASP.NET Web Forms no modelo Web Application, Visual Studio 2022, um projeto Web; P01a resolvida em `docs/PENDENCIAS.md`.


## T01 — Estrutura e navegação (implementação)

Sem bloqueio de escolha técnica desde P01a.

- [x] Criar `PortalGpfa.sln` e `PortalGpfa.Web` com alvo `.NET Framework 4.8`, `LangVersion` 7.3 e modelo Web Application. Evidência: arquivos no repositório; XML válido conferido no Linux.
- [x] Separar `Dominio`, `Aplicacao`, `Infraestrutura` e apresentação Web, sem classes vazias nem projetos adicionais. Evidência: estrutura separada; naquele bloco, nenhum tipo fictício foi criado.
- [x] Criar Master Page com cabeçalho, navegação, rodapé e ContentPlaceHolders. Evidência: `Site.Master` e code-behind.
- [x] Criar página inicial, página de membros e página de projetos com estado vazio informativo. Evidência: `Default.aspx`, `Membros.aspx`, `Projetos.aspx`.
- [x] Criar CSS local simples, responsivo e acessível. Evidência: `Conteudo/Site.css`.
- [x] Verificar no Linux estrutura, XML, referências do `.csproj`, namespaces, `Inherits`, controles/designer e correspondência dos ContentPlaceHolders. Evidência: script de conferência executado; resultados no README.

## T01-V — Validação no Windows

- [ ] Abrir `PortalGpfa.sln` no Visual Studio 2022 sem erro de projeto.
- [ ] Confirmar carga de trabalho ASP.NET, targeting pack 4.8 e IIS Express instalados.
- [ ] Build da solução sem erros.
- [ ] Executar pelo IIS Express e abrir as três páginas.
- [ ] Conferir Master Page, navegação, item ativo, links e `Page_Load` do rodapé.
- [ ] Conferir layout estreito/largo, teclado, foco, contraste e ausência de links quebrados.
- [ ] Registrar versão observada do ambiente e resultado em `docs/PENDENCIAS.md` e no README.

Não marcar esta seção com base em inspeção estática ou prévia HTML.

## T02 — Modelo e massa de dados (implementação)

Revisão estática de T01 feita. T01-V continua pendente e não bloqueia a implementação do domínio.

- [x] Implementar entidades e relacionamentos aprovados em `Dominio`, sem dependência de `System.Web`, Session, controles ou SQL.
- [x] Criar massa fictícia determinística em `Infraestrutura/CargaPortalFicticio.cs`, cobrindo pesquisadores, estudantes de graduação e pós-graduação, técnico, projetos em andamento/concluídos, orientações atuais/passadas, coorientador interno e externo e participações.
- [x] Garantir exatamente cinco artigos por membro e validar referências, IDs, duplicidades, estudante com projeto e orientação, coordenador pesquisador e no máximo uma orientação atual por estudante na construção de `EstadoPortal`.
- [x] Verificar invariantes com testes isolados, compilando os arquivos reais de domínio, aplicação e carga com `LangVersion` 7.3. Evidência histórica: 105 verificações em 01/12/2026. Revisão de 02/12/2026: **122 verificações aprovadas em cópia isolada .NET 10**, incluindo estudante ativo sem orientação atual, duas orientações atuais, orientador não cadastrado, concluído com passada, bolsa separada do nível e artigo sem link. O alvo original `net9.0` não foi executado nesta máquina.
- [x] Conectar o estado à Session por ponto central `SessaoPortal.Obter()`, inicializando com `CargaPortalFicticio.Criar()` somente quando ausente e reutilizando a mesma instância. Evidência: `SessaoPortal.cs` e `sessionState mode="InProc"` no `Web.config`.

## T02-V — Validação do domínio no ambiente alvo

- [ ] Compilar domínio, aplicação e carga dentro do projeto `.NET Framework 4.8` no Visual Studio 2022.
- [ ] Reexecutar as verificações de invariantes no ambiente alvo, se houver ferramenta de teste disponível.
- [ ] Confirmar que o build do projeto Web Forms inclui os novos arquivos.

O teste isolado no Linux não valida o build .NET Framework nem o comportamento Web Forms.

**P06 — decisão do grupo em 02/12/2026:** estudante ativo tem exatamente uma orientação atual de pesquisador cadastrado; concluído pode manter somente orientação passada. A decisão foi autorizada pelo grupo nesta revisão, não recebida como esclarecimento do professor.

Não implementar cadastro incompleto, transições históricas ou cálculo de verba por pesquisador.

## T03 — Diretório e perfis (implementação)

- [x] Listar os sete membros com nome, tipo, situação/bolsa, avatar ilustrativo e link usando `Repeater` e Data Binding em `Membros.aspx`.
- [x] Criar `PerfilMembro.aspx?id=...` com identificação, situação/bolsa, formação, biografia, avatar ilustrativo, links, pretensões e cinco artigos.
- [x] Exibir relações por tipo: orientandos atuais/passados do pesquisador; orientação/coorientadores/projetos do estudante; aviso para técnico.
- [x] Linkar coorientador interno ao perfil e manter externo como texto.
- [x] Tratar identificador ausente, malformado ou inexistente com mensagem e link de retorno; status 404.
- [x] Codificar textos dinâmicos (`Literal Mode="Encode"` e `<%#: %>`) e validar links científicos com `Urls.EhHttp`.
- [x] Exibir orientação passada com rótulo “Passado”, sem apresentá-la como atual.

## T04 — Projetos (implementação)

- [x] Exibir cards com título, descrição, situação e link para detalhe em `Projetos.aspx`.
- [x] Criar `ProjetoDetalhe.aspx?id=...` com título, descrição, situação, coordenador, pesquisadores, estudantes e verba.
- [x] Formatar verba em pt-BR e exibir “Financiamento não informado” quando ausente.
- [x] Não exibir cálculo de verba por pesquisador.
- [x] Tratar identificador inválido ou inexistente com mensagem e retorno.

## T05 — Interface, ciclo de vida e sessão (implementação)

- [x] Atualizar o CSS local para cards de membros/projetos, perfil, listas de relações e detalhe.
- [x] Fazer binding somente sob `!IsPostBack` e exibir estado vazio apenas quando a coleção estiver vazia.
- [x] Centralizar a Session em `SessaoPortal`, sem acesso em `Application_Start`.
- [x] Manter avatares, CSS e demais recursos locais.
- [ ] Testar navegação completa e retorno às listagens no Windows.
- [ ] Testar requests/postbacks existentes sem recriação indevida dos dados.
- [ ] Verificar isolamento entre sessões e comportamento após expiração.
- [ ] Conferir layout em tela estreita e larga, teclado, foco, contraste e imagens.
- [ ] Conferir visualmente a ausência de HTML injetado nos dados exibidos.

## T05-V — Validação de dados e sessão no Windows

- [ ] Build e execução no IIS Express.
- [ ] Abrir membros, cada perfil, projetos e cada detalhe pelos links.
- [ ] Testar `id` ausente, `0`, `abc` e inexistente nas duas páginas de detalhe.
- [ ] Conferir Diego e Elisa ativos com orientação atual; Felipe concluído com orientação passada e sem orientador atual.
- [ ] Conferir Diego como bolsista de iniciação científica na graduação; Elisa ativa sem bolsa de IC.
- [ ] Conferir verba em pt-BR e “Financiamento não informado” no projeto 103.
- [ ] Conferir os postbacks existentes nos filtros de membros/projetos e no painel de ciclo de vida; confirmar que a Session não é recriada a cada postback.
- [ ] Abrir duas sessões/navegadores e confirmar isolamento.
- [ ] Reiniciar o IIS Express ou aguardar a expiração e confirmar recriação da carga.
- [ ] Registrar ambiente, resultados e limitações no README e em PENDENCIAS.

Não criar botões de escrita apenas para gerar um postback; verificar os controles efetivamente implementados.

## T06 — Validação na universidade e fechamento

- [ ] Build real sem erros no ambiente alvo.
- [ ] Execução real de todas as páginas e vínculos.
- [ ] Conferência de RN01–RN07 e RF01–RF07.
- [ ] Documentar comandos reais, ambiente, resultados e limitações no README.
- [ ] Registrar o que foi verificado no Linux e o que foi verificado em Windows, separadamente.
- [ ] Revisar os quatro critérios da rubrica e preparar roteiro curto de demonstração.

Não marcar concluído com base apenas em inspeção estática, stubs ou prévia HTML.

## Fora da execução atual

Parte 2: modelagem relacional, persistência, CRUD e relatórios financeiros. Será planejada depois, mediante solicitação e esclarecimento das pendências pertinentes.
