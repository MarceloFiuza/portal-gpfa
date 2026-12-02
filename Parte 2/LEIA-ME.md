# Parte 2 — Portal GPFA (sistema consolidado)

Esta pasta contém a **Parte 2** do projeto final da disciplina de Programação Web: o Portal GPFA consolidado, com banco relacional, CRUD, autenticação, relatórios, testes de integração e testes E2E.

## Integrantes do grupo

- RENAN ALVES TAVARES
- GABRIEL MARTINS ALVES
- VANESSA RODRIGUES DE OLIVEIRA
- VANUSA RODRIGUES DE OLIVEIRA
- MARCELO FIUZA PEREIRA

Os nomes, perfis, publicações e projetos exibidos na aplicação são fictícios e não correspondem necessariamente aos integrantes acima.

## Conteúdo

```text
.
├── LEIA-ME.md
├── GPFA-Portal-Cientifico/        código-fonte, banco, documentação, testes e vídeo
└── evidencias/                    capturas de tela da validação (também em docs/evidencias)
```

O projeto completo está em `GPFA-Portal-Cientifico/`. Consulte o `README.md` de lá para a visão geral e o passo a passo detalhado.

## Requisitos

- Windows 10/11.
- Visual Studio 2022 com carga **Desenvolvimento Web e ASP.NET**.
- .NET Framework 4.8.
- SQL Server Express LocalDB (`MSSQLLocalDB`).
- `sqlcmd`.
- Node.js 20+ (apenas para os testes E2E).

## Execução rápida

```powershell
cd GPFA-Portal-Cientifico
powershell -ExecutionPolicy Bypass -File .\scripts\Setup-Database.ps1 -Recreate
```

1. Abra `GPFA.sln` no Visual Studio 2022.
2. Defina `GPFA.Portal` como projeto de inicialização.
3. Pressione **F5** (IIS Express) e acesse `http://localhost:54321/`.

Alternativa por linha de comando:

```powershell
msbuild GPFA.sln /t:Restore,Build /p:Configuration=Debug
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"$PWD\src\GPFA.Portal" /port:54321 /systray:false
```

## Usuários de demonstração

| Perfil | Login | Senha |
|---|---|---|
| Administrador | `admin` | `Gpfa@2026` |
| Coordenador | `coordenador` | `Coord@2026` |
| Pesquisador | `pesquisador` | `Pesq@2026` |

## Testes

```powershell
dotnet test .\tests\GPFA.Tests\GPFA.Tests.csproj
cd .\tests\e2e
npm install
npx playwright test
```

Resultados esperados: **84 testes de integração** e **14 testes E2E** aprovados. Detalhes em `GPFA-Portal-Cientifico/docs/RELATORIO_DE_TESTES.md`.

## Documentação obrigatória

- `GPFA-Portal-Cientifico/docs/PLANO_DE_MERGE.md` — diagnóstico dos dois repositórios, matriz comparativa, arquitetura e migração.
- `GPFA-Portal-Cientifico/docs/RELATORIO_DE_TESTES.md` — execuções reais, defeitos e limitações.
- `GPFA-Portal-Cientifico/docs/MANIFESTO_DAS_ENTREGAS.md` — conteúdo dos dois ZIPs e rastreabilidade com o PDF.
- `GPFA-Portal-Cientifico/docs/01` a `GPFA-Portal-Cientifico/docs/15` — requisitos, histórias, modelagem, MER/DER, arquitetura, manuais e decisões.
- `GPFA-Portal-Cientifico/docs/demonstracao/portal-gpfa-demo.mp4` — demonstração real gravada com Playwright.

## Observação sobre esta organização

O material da Parte 2 foi transportado para este repositório preservando a estrutura interna do projeto. O histórico de consolidação e o texto do PR original continuam disponíveis em `GPFA-Portal-Cientifico/docs/` como registro documental; a validação funcional da Parte 2 não foi refeita nesta organização.

## Aviso

Todos os nomes, projetos, publicações e valores são fictícios e destinados à avaliação acadêmica.
