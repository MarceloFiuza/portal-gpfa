# Portal GPFA — Parte 1 (Web Forms em memória)

Projeto acadêmico de portal de visibilidade científica e gestão de projetos do **Grupo de Pesquisa sobre Formigas Atômicas (GPFA)**, em **C# 7.3 / ASP.NET Web Forms / .NET Framework 4.8**.

Esta é a **Parte 1** da disciplina: o esqueleto visual e de navegação das entidades em memória, antes da integração com o banco relacional. A Parte 2 é escopo separado e não integra esta entrega.

> **Dados fictícios:** nomes, artigos, projetos, valores e links `example.org` são de demonstração. Não representam pessoas, instituições ou financiamentos reais. Os avatares SVG são representações ilustrativas, não fotografias.

> **Evidência histórica:** a tabela de resultados abaixo registra a execução de 01/12/2026, anterior às correções desta revisão. Ela não deve ser lida como validação da versão atual. A separação entre evidência anterior e verificações desta revisão está em `docs/RELATORIO_REVISAO_2026-12-02.md`.

---

## Estado da entrega

| Item | Situação |
|---|---|
| Build no Windows (VS 2022 / MSBuild 17 / .NET Framework 4.8) | Registrado como aprovado em 01/12/2026; não reproduzido nesta revisão |
| Execução no IIS Express | Registrada em 01/12/2026; não reproduzida nesta revisão |
| Domínio e aplicação (harness) | 105 verificações na evidência histórica; **122 na cópia isolada .NET 10 desta revisão**; alvo `net9.0` pendente |
| Testes E2E (Playwright, Chrome) | 7 aprovações históricas; suíte ampliada nesta revisão, execução pendente de aplicação Web Forms |
| Responsividade | Evidência histórica em quatro resoluções; revalidação pendente |
| Evidências | `evidencias/` (capturas e resultados anteriores) + relatório desta revisão |

### Correções realizadas na consolidação

1. **`CS0119` em `Rotulos.cs`:** o método `SituacaoProjeto` tinha o mesmo nome do enum; a referência foi qualificada. O projeto passou a compilar na validação histórica.
2. **CSS não carregava:** o `link` dentro de `<head runat="server">` usava `<%= ResolveUrl(...) %>` e era renderizado como texto. Passou a usar `runat="server"` com `~/Conteudo/Site.css`.
3. **Sem postbacks:** foram adicionados filtros com `TextBox`/`DropDownList`/`Button` e um painel de ciclo de vida com ViewState, Session e `IsPostBack`.
4. **Identidade visual:** paleta azul/turquesa/dourada, hero, faixa de indicadores e tipografia alinhadas ao Portal GPFA da Parte 2.
5. **Acessibilidade:** link “Pular para o conteúdo”, foco visível, rótulos, `aria-current` no menu, textos alternativos e favicon local.

### Correções desta revisão (02/12/2026)

1. Situação acadêmica (`Ativo`/`Concluido`) no estudante; estudantes ativos exigem exatamente uma orientação atual.
2. Bolsista de iniciação científica representado separadamente do nível acadêmico; Diego é o exemplo.
3. Link http/https obrigatório nos artigos; links fictícios existentes preservados.
4. Codificação da saída da busca de membros e mensagens distintas para filtro sem resultado.
5. Coorientador interno com link para o perfil; externo permanece texto.
6. Ajustes de foco visível, espaçamento e textos de estado vazio.
7. Documentação, pendências e caminhos de execução revisados.

---

## Escopo

- **Parte 1 (02/12/2026):** modelo orientado a objetos, vitrine de membros e projetos, perfis, navegação, Master Page, controles de servidor, Data Binding, ciclo de vida e dados em memória.
- **Parte 2 (fora desta entrega):** banco SQL Server/LocalDB, CRUD, relatórios e financiamentos. Não analisada nem incorporada nesta cópia.
- Autenticação, upload e integrações externas não fazem parte desta entrega; os links de Lattes/ORCID/Scholar são endereços externos de exemplo.

---

## Estrutura

```text
PortalGpfa.sln
PortalGpfa.Web/
  PortalGpfa.Web.csproj
  Web.config
  Site.Master / Site.Master.cs / Site.Master.designer.cs
  Default.aspx
  Membros.aspx / PerfilMembro.aspx
  Projetos.aspx / ProjetoDetalhe.aspx
  SessaoPortal.cs          ponto único de acesso à Session
  Rotulos.cs               rótulos de apresentação
  Urls.cs                  validação de links http/https
  Conteudo/
    Site.css
    Imagens/               avatares SVG e favicon
  Dominio/
    Membro.cs / Pesquisador.cs / Estudante.cs / Tecnico.cs
    Projeto.cs / Artigo.cs
    VinculoOrientacao.cs / Coorientador.cs
    ParticipacaoPesquisador.cs / VinculoEstudanteProjeto.cs
    EstadoPortal.cs        agregado e invariantes
    Guarda.cs
  Aplicacao/
    ConsultasPortal.cs     consultas de leitura
  Infraestrutura/
    CargaPortalFicticio.cs carga determinística
verificacoes/DominioAplicacao/  harness de domínio (fora da solução)
tests/e2e/                      testes Playwright
docs/                           requisitos, arquitetura, modelagem e testes
```

---

## Modelo e invariantes

- `Membro` abstrato: nome, formação, biografia, avatar ilustrativo local, links científicos, pretensões e **exatamente cinco artigos**.
- `Pesquisador : Membro`: elegível a orientação principal e coordenação.
- `Estudante : Membro`: nível de graduação ou pós-graduação, situação acadêmica (`Ativo`/`Concluido`) e condição separada de bolsista de iniciação científica; vínculos no agregado.
- `Tecnico : Membro`: perfil público sem relações acadêmicas obrigatórias.
- `Projeto`: título, descrição, situação (em andamento/concluído), verba opcional e **um único coordenador pesquisador**.
- `VinculoOrientacao`: orientador pesquisador, estudante e indicação atual/passada.
- `Coorientador`: interno referencia pesquisador; externo é apenas nome.
- `ParticipacaoPesquisador` e `VinculoEstudanteProjeto`: relações N:N.

O agregado `EstadoPortal` valida na construção:

- todo estudante tem ao menos um projeto e ao menos um vínculo de orientação;
- estudante ativo tem exatamente uma orientação principal atual, de pesquisador cadastrado;
- estudante concluído não tem orientação atual e pode manter somente o histórico passado;
- coorientadores externos não exigem cadastro;
- cada projeto tem exatamente um coordenador pesquisador;
- cada membro tem exatamente cinco artigos, sem repetição, com link http/https obrigatório;
- IDs e vínculos não se repetem.

**Decisão de grupo (02/12/2026):** a situação acadêmica distingue estudante ativo de concluído. Essa interpretação foi autorizada pelo grupo para esta revisão; não é um esclarecimento recebido do professor. Diego e Elisa são ativos; Felipe é concluído e mantém o vínculo passado. A condição de bolsista de iniciação científica é independente do nível acadêmico.

---

## Sessão e ciclo de vida

1. A página chama `SessaoPortal.Obter()`.
2. `SessaoPortal` lê `EstadoPortal` da `Session`; se ausente, chama `CargaPortalFicticio.Criar()` e guarda a instância.
3. As telas usam `ConsultasPortal` e Data Binding para apresentar os objetos.
4. A página inicial mostra `IsPostBack`, contador de cliques em ViewState, membros/projetos na Session e botões para postback e recriação da sessão.
5. A configuração é `sessionState mode="InProc"`, timeout de 20 minutos. Reiniciar o IIS Express ou expirar a sessão recria a carga fictícia.

---

## Como executar no Windows

### Visual Studio 2022

1. Abra `PortalGpfa.sln`.
2. Confirme `PortalGpfa.Web` como projeto de inicialização.
3. Compile com **Build > Build Solution** (`Ctrl+Shift+B`).
4. Execute com **IIS Express** (`F5`).

### Linha de comando

Execute em **Developer PowerShell for VS 2022**:

```powershell
msbuild PortalGpfa.sln /t:Build /p:Configuration=Debug
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"$PWD\PortalGpfa.Web" /port:54322 /systray:false
```

Acesse `http://localhost:54322/`. O F5 do Visual Studio usa a porta configurada em `PortalGpfa.Web.csproj` (`62345` neste projeto); nesse caso, defina `GPFA_PARTE1_URL` antes do E2E.

### Pré-requisitos dos testes

- .NET Framework 4.8 Developer Pack/Targeting Pack e IIS Express para a aplicação Web.
- SDK .NET com suporte ao alvo `net9.0` do harness (o alvo original foi preservado).
- Node.js 20+ e Google Chrome para o Playwright (a configuração usa `channel: 'chrome'`).

### Testes

```powershell
# Domínio e aplicação (fora da solução Web)
dotnet run --project verificacoes\DominioAplicacao\PortalGpfa.Verificacoes.DominioAplicacao.csproj

# E2E (com o IIS Express em execução)
cd tests\e2e
npm ci
npx playwright test
```

O harness revisado foi executado em uma cópia isolada com runtime .NET 10 (122 verificações aprovadas); o alvo original `net9.0` e o build Web Forms ainda exigem o ambiente Windows adequado. Consulte `docs/RELATORIO_REVISAO_2026-12-02.md`.

---

## Páginas para conferir

| URL | Conteúdo |
|---|---|
| `/Default.aspx` | Hero, indicadores, pilares e painel de ciclo de vida/Session. |
| `/Membros.aspx` | Sete membros fictícios com busca por nome, formação, tipo, situação ou bolsa. |
| `/PerfilMembro.aspx?id=1` | Pesquisadora com cinco artigos, orientandos atuais e passados. |
| `/PerfilMembro.aspx?id=4` | Diego, estudante ativo e bolsista de iniciação científica, com coorientadora externa e dois projetos. |
| `/PerfilMembro.aspx?id=5` | Elisa, estudante ativa, com coorientadora interna e externa. |
| `/PerfilMembro.aspx?id=6` | Felipe, estudante concluído, apenas com orientação passada (rótulo “Passado”). |
| `/PerfilMembro.aspx?id=7` | Técnica sem relações acadêmicas. |
| `/Projetos.aspx` | Cards de dois projetos em andamento e um concluído, com filtro por texto/situação. |
| `/ProjetoDetalhe.aspx?id=101` | Coordenador, pesquisadores, estudantes e verba em pt-BR. |
| `/ProjetoDetalhe.aspx?id=103` | Projeto concluído sem financiamento informado. |
| IDs ausentes/inválidos | Mensagem amigável, status 404 e link de retorno. |

---

## Documentação

| Documento | Conteúdo |
|---|---|
| [`docs/REQUISITOS.md`](docs/REQUISITOS.md) | RF, RN e critérios de aceitação. |
| [`docs/ARQUITETURA.md`](docs/ARQUITETURA.md) | Separação de responsabilidades e estrutura. |
| [`docs/MODELAGEM.md`](docs/MODELAGEM.md) | Diagrama de classes, MER/DER conceitual e casos de uso. |
| [`docs/HISTORIAS_DE_USUARIO.md`](docs/HISTORIAS_DE_USUARIO.md) | Histórias no padrão “Como… quero… para…”. |
| [`docs/RELATORIO_DE_TESTES.md`](docs/RELATORIO_DE_TESTES.md) | Evidência histórica de 01/12/2026 e limitações da versão anterior. |
| [`docs/RELATORIO_REVISAO_2026-12-02.md`](docs/RELATORIO_REVISAO_2026-12-02.md) | Verificações desta revisão e bloqueios de ambiente. |
| [`docs/MAPA_REQUISITOS.md`](docs/MAPA_REQUISITOS.md) | Rastreabilidade entre PDF e artefatos. |
| [`docs/VALIDACAO_WINDOWS.md`](docs/VALIDACAO_WINDOWS.md) | Roteiro de validação e URLs. |
| [`docs/PENDENCIAS.md`](docs/PENDENCIAS.md) | Decisões e pendências. |

Estes documentos são de apoio; o PDF não exige expressamente um conjunto de documentos além da aplicação.

---

## Origem

Projeto baseado em `Projeto Final da disciplina.pdf` e em referências de implementação do grupo. A Parte 2 é contexto separado e não integra esta entrega.
