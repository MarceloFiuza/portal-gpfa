# Parte 1 — Portal GPFA (Web Forms em memória)

Trabalho final da disciplina **Programação Web**: esqueleto visual e de navegação do Portal GPFA em ASP.NET Web Forms, com dados em memória, Master Page, controles de servidor, Data Binding, ciclo de vida, ViewState e Session.

## Integrantes do grupo

- RENAN ALVES TAVARES
- GABRIEL MARTINS ALVES
- VANESSA RODRIGUES DE OLIVEIRA
- VANUSA RODRIGUES DE OLIVEIRA
- MARCELO FIUZA PEREIRA

Os nomes, perfis, artigos, projetos e valores exibidos na aplicação são fictícios e não correspondem aos integrantes acima. Os avatares SVG são representações ilustrativas, não fotografias reais.

## Conteúdo

```text
.
├── LEIA-ME.md
├── portal-gpfa/          código-fonte, documentação e testes E2E
└── evidencias/           capturas e resultados da revisão anterior
```

## Localização da solução

- Solução: `portal-gpfa/PortalGpfa.sln`
- Projeto Web: `portal-gpfa/PortalGpfa.Web/PortalGpfa.Web.csproj`
- Documentação de apoio: `portal-gpfa/docs/`
- Harness de domínio: `portal-gpfa/verificacoes/DominioAplicacao/`
- Testes E2E: `portal-gpfa/tests/e2e/`

## Requisitos

- Windows 10/11.
- Visual Studio 2022 com a carga **Desenvolvimento Web e ASP.NET**.
- .NET Framework 4.8 **Developer Pack/Targeting Pack** e IIS Express.
- Para o harness: SDK .NET com suporte ao alvo declarado `net9.0` (o projeto de verificação está fora da solução Web e preserva esse alvo). O SDK exato deve ser conferido no ambiente usado.
- Node.js **20 ou superior** para o Playwright 1.65.2.
- Google Chrome instalado: a configuração E2E usa `channel: 'chrome'` e não baixa um Chromium substituto.

## Execução rápida

1. Abra `portal-gpfa/PortalGpfa.sln` no Visual Studio 2022.
2. Compile e execute com **IIS Express**.
3. Acesse a URL exibida. O comando abaixo usa `http://localhost:54322/`; o F5 do projeto pode usar `http://localhost:62345/`.

Em **Developer PowerShell for VS 2022**, a partir desta pasta:

```powershell
cd portal-gpfa
msbuild PortalGpfa.sln /t:Build /p:Configuration=Debug
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"$PWD\PortalGpfa.Web" /port:54322 /systray:false
```

Se usar a porta do Visual Studio, ajuste também a URL dos testes:

```powershell
$env:GPFA_PARTE1_URL = "http://localhost:62345"
```

## O que conferir

- `/Default.aspx` — hero, indicadores, pilares e painel de ciclo de vida/Session.
- `/Membros.aspx` — diretório com busca por nome, formação, tipo, situação ou bolsa.
- `/PerfilMembro.aspx?id=1` — perfil com exatamente cinco artigos, orientandos atuais e passados.
- `/PerfilMembro.aspx?id=4` — Diego, estudante ativo, bolsista de iniciação científica, com coorientadora externa e dois projetos.
- `/PerfilMembro.aspx?id=5` — Elisa, estudante ativa, com coorientadora interna e externa.
- `/PerfilMembro.aspx?id=6` — Felipe, estudante concluído, apenas com orientação passada (rótulo “Passado”).
- `/PerfilMembro.aspx?id=7` — técnica sem relações acadêmicas.
- `/Projetos.aspx` — cards de dois projetos em andamento e um concluído, com filtro por texto e situação.
- `/ProjetoDetalhe.aspx?id=101` — coordenador, participantes, estudantes e verba em pt-BR.
- `/ProjetoDetalhe.aspx?id=103` — projeto concluído sem financiamento informado.

## Testes

A partir de `portal-gpfa`:

```powershell
# Domínio e aplicação (fora da solução Web)
dotnet run --project verificacoes\DominioAplicacao\PortalGpfa.Verificacoes.DominioAplicacao.csproj

# E2E (com o IIS Express em execução)
cd tests\e2e
npm ci
npx playwright test
```

O harness revisado foi executado em uma cópia isolada com runtime .NET 10 e produziu **122 verificações aprovadas**. O alvo original `net9.0` não foi executado nesta máquina; a execução no alvo e o build Web Forms continuam pendentes de um ambiente Windows adequado. A suíte E2E revisada tem **15 casos descobertos** por `npx playwright test --list`; a execução depende da aplicação Web Forms em execução. Consulte `portal-gpfa/docs/RELATORIO_REVISAO_2026-12-02.md`.

## Documentação de apoio

Estes documentos apoiam a avaliação, mas não são exigidos expressamente pelo PDF do professor:

- `portal-gpfa/docs/REQUISITOS.md` — requisitos funcionais, regras e critérios.
- `portal-gpfa/docs/HISTORIAS_DE_USUARIO.md` — histórias no padrão “Como… quero… para…”.
- `portal-gpfa/docs/MODELAGEM.md` — casos de uso, classes, MER/DER e sequência (Mermaid).
- `portal-gpfa/docs/ARQUITETURA.md` — camadas, responsabilidades e decisões.
- `portal-gpfa/docs/MAPA_REQUISITOS.md` — rastreabilidade com o PDF.
- `portal-gpfa/docs/RELATORIO_DE_TESTES.md` — evidência histórica de 01/12/2026, anterior às correções desta revisão.
- `portal-gpfa/docs/RELATORIO_REVISAO_2026-12-02.md` — verificações desta revisão e bloqueios.
- `portal-gpfa/docs/VALIDACAO_WINDOWS.md` — roteiro reproduzível.
- `portal-gpfa/docs/PENDENCIAS.md` — decisões e pendências.

## Aviso

Todos os nomes, artigos, projetos e valores são fictícios e destinados à avaliação acadêmica. A Parte 2 não integra esta entrega e permanece fora do escopo.
