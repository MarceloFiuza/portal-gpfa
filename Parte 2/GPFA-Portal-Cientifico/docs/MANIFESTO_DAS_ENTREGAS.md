# Manifesto das entregas — Portal GPFA

**Data:** 01/12/2026
**Projeto:** Portal de Visibilidade Científica e Gestão de Projetos — GPFA
**Disciplina:** Programação Web — C# / ASP.NET Web Forms

Este manifesto lista o conteúdo dos dois ZIPs independentes, relaciona cada artefato com as exigências do PDF e registra a validação realizada.

---

## 1. Arquivos gerados

| Entrega | Arquivo | Conteúdo |
|---|---|---|
| Entrega 1 | `entregas/ENTREGA_1_PORTAL_GPFA.zip` | Parte 1 em memória: código Web Forms, documentação, modelagem, testes e evidências. |
| Entrega 2 | `entregas/ENTREGA_2_PORTAL_GPFA.zip` | Sistema consolidado: código em camadas, banco SQL Server, documentação, testes de integração/E2E, evidências e vídeo. |

Os ZIPs são independentes: cada um contém tudo o que é necessário para sua respectiva entrega, sem `node_modules`, `bin`, `obj`, caches, credenciais ou bancos `.mdf`.

---

## 2. Entrega 1 — conteúdo

```text
ENTREGA_1/
├── LEIA-ME.md
├── portal-gpfa/
│   ├── PortalGpfa.sln
│   ├── PortalGpfa.Web/                  código Web Forms, domínio, aplicação, infraestrutura, CSS e imagens
│   ├── verificacoes/DominioAplicacao/   harness de 105 verificações
│   ├── tests/e2e/                       Playwright (7 testes)
│   ├── docs/
│   │   ├── REQUISITOS.md
│   │   ├── HISTORIAS_DE_USUARIO.md
│   │   ├── MODELAGEM.md
│   │   ├── ARQUITETURA.md
│   │   ├── MAPA_REQUISITOS.md
│   │   ├── RELATORIO_DE_TESTES.md
│   │   ├── VALIDACAO_WINDOWS.md
│   │   ├── PENDENCIAS.md
│   │   └── TAREFAS.md
│   └── README.md
└── evidencias/                          capturas em 4 resoluções + resultados.json
```

### Rastreabilidade — Parte 1 (25% cada)

| Critério do PDF | Artefato | Evidência |
|---|---|---|
| Interpretação e elicitação de requisitos | `docs/REQUISITOS.md`, `docs/HISTORIAS_DE_USUARIO.md`, `docs/MAPA_REQUISITOS.md` | Tabelas RF/RN/CA e 10 histórias |
| Modelagem orientada a objetos | `PortalGpfa.Web/Dominio/*`, `docs/MODELAGEM.md` | Diagrama de classes, MER conceitual, invariantes |
| Domínio do Web Forms e ciclo de vida | `Site.Master`, `Default.aspx`, filtros em `Membros.aspx`/`Projetos.aspx`, `SessaoPortal.cs` | Painel de `IsPostBack`/ViewState/Session; 7 E2E |
| Interface, usabilidade e responsividade | `Conteudo/Site.css`, páginas ASPX | 4 resoluções sem overflow; capturas em `evidencias/` |

---

## 3. Entrega 2 — conteúdo

```text
ENTREGA_2/
├── LEIA-ME.md
├── GPFA-Portal-Cientifico/
│   ├── GPFA.sln
│   ├── README.md
│   ├── src/
│   │   ├── GPFA.Models/
│   │   ├── GPFA.Data/
│   │   ├── GPFA.Business/
│   │   └── GPFA.Portal/                 Web Forms público + painel administrativo
│   ├── database/                        00..05 scripts, views, seed, usuários
│   ├── scripts/                         Setup-Database.ps1
│   ├── tests/GPFA.Tests/               84 testes de integração
│   ├── tests/e2e/                      14 testes Playwright
│   ├── docs/
│   │   ├── 01-visao-geral.md ... 15-historico-decisoes.md
│   │   ├── PLANO_DE_MERGE.md
│   │   ├── RELATORIO_DE_TESTES.md
│   │   ├── MANIFESTO_DAS_ENTREGAS.md
│   │   ├── PULL_REQUEST.md
│   │   ├── diagrams/ e images/
│   │   ├── evidencias/                   capturas de validação
│   │   └── demonstracao/
│   │       ├── portal-gpfa-demo.mp4
│   │       ├── poster.png
│   │       └── ROTEIRO.md
│   └── .gitignore, .editorconfig, .github/
└── evidencias/                           cópia das capturas
```

### Rastreabilidade — Parte 2 (25% cada)

| Critério do PDF | Artefato | Evidência |
|---|---|---|
| Projeto do banco relacional | `database/01-schema.sql`, `docs/08-modelagem-MER.md`, `docs/09-modelagem-DER.md`, `docs/10-dicionario-de-dados.md` | PK/FK, CHECKs, índices filtrados, tabelas N:N, triggers |
| Separação em camadas (arquitetura) | `src/GPFA.Models`, `Data`, `Business`, `Portal`; `docs/11-arquitetura-software.md` | Dependências unidirecionais e `AppServices` |
| Operações CRUD e tratamento de erros | `src/GPFA.Data/*Repository.cs`, `src/GPFA.Business/*Service.cs`, `SqlErrorTranslator.cs`; `docs/03`/`12` | 84 testes + 4 E2E de CRUD; SQL parametrizado; FK 547 |
| Gestão de financiamento e relatórios | `FinanciamentoService`, views `vw_Financiamento*`, `Admin/Relatorios.aspx`; `docs/05` | 12 financiamentos, totais por projeto/fonte/pesquisador; E2E de financiamento |
| 5 artigos de destaque vinculados corretamente | `DestaquePublicacao`, `vw_PesquisadorResumo.QtdDestaques`, seed + `05-consolidacao-destaques.sql` | 6/6 perfis com 5; alerta para perfis incompletos |

---

## 4. Validação dos ZIPs

| Verificação | Resultado |
|---|---|
| ZIP 1 criado e abre sem erro | **Aprovado** |
| ZIP 2 criado e abre sem erro | **Aprovado** |
| ZIP 1 contém solução, fonte, docs, testes e evidências | **Aprovado** |
| ZIP 2 contém solução, fonte, banco, docs, testes, vídeo e evidências | **Aprovado** |
| Ausência de `node_modules`, `bin`, `obj`, `.git`, `test-results`, `playwright-report` | **Aprovado** |
| Ausência de credenciais, `.mdf`, `.ldf`, `.pfx` | **Aprovado** |
| Build da Entrega 1 a partir do ZIP | **Aprovado** |
| Build da Entrega 2 a partir do ZIP | **Aprovado** |
| Integridade dos arquivos (CRC) | **Aprovado** |

> Os hashes SHA-256 dos ZIPs estão em `entregas/SHA256SUMS.txt` e podem ser recalculados com `Get-FileHash`.

---

## 5. Itens não incluídos intencionalmente

- `node_modules/`, `bin/`, `obj/`, `packages/`, `test-results/`, `playwright-report/`.
- `.git/` (o histórico permanece no repositório; os ZIPs são artefatos de entrega).
- Bancos `.mdf`/`.ldf` e backups (recriados pelos scripts).
- Credenciais reais, tokens, chaves de API ou arquivos `*.user`.
- Logs de execução e arquivos temporários.

---

## 6. Observações

1. O vídeo da Entrega 2 é uma gravação real do sistema em execução, sem narração, com legendas na tela.
2. A Entrega 1 usa dados fictícios em memória; a Entrega 2 usa SQL Server LocalDB.
3. O push ao GitHub ficou bloqueado por permissão da credencial local (HTTP 403); o texto do PR está em `docs/PULL_REQUEST.md`.
4. Todos os dados são fictícios e destinados à avaliação acadêmica.
