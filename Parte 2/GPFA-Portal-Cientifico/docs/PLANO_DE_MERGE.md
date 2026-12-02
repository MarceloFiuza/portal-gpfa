# Plano de merge — Portal GPFA consolidado

**Data:** 01/12/2026
**Repositório de destino:** `Renan2004a/GPFA-Portal-Cientifico` (branch `feature/merge-portal-gpfa`)
**Repositório de referência:** `MarceloFiuza/portal-gpfa` (commit `26e468d`)
**Base do destino analisada:** commit `ecd2431`

---

## 1. Diagnóstico executivo

### 1.1 Repositório A — `portal-gpfa`

| Aspecto | Situação observada |
|---|---|
| Stack | C# 7.3, .NET Framework 4.8, ASP.NET Web Forms (Web Application), um único projeto Web. |
| Arquitetura | Separação lógica em `Dominio`, `Aplicacao`, `Infraestrutura` e Web; estado em memória por `EstadoPortal`. |
| Funcionalidades | Diretório de membros, perfis individuais, cinco artigos, orientandos atuais/passados, coorientadores internos/externos, projetos e detalhe com verba. |
| Pontos fortes | Modelo OO rico, invariantes fortes no agregado `EstadoPortal`, acessibilidade, CSS local sem CDN, documentação honesta. |
| Problemas encontrados | **Não compilava** (`CS0119` em `Rotulos.SituacaoProjeto`); link de CSS dentro de `<head runat="server">` era renderizado como texto literal; massa fictícia menor; sem autenticação, banco, CRUD ou relatórios. |
| Testes | Harness de domínio/aplicação com 105 verificações (após retarget do harness para `net9.0`); nenhum teste de Web Forms antes desta consolidação. |

### 1.2 Repositório B — `GPFA-Portal-Cientifico`

| Aspecto | Situação observada |
|---|---|
| Stack | C# 7.3, ASP.NET Web Forms, .NET Framework 4.8.1 (retarget para 4.8), SQL Server LocalDB, ADO.NET, Bootstrap vendorizado. |
| Arquitetura | `Models` → `Data` → `Business` → `Portal`, com `AppServices` como raiz de composição; `Tests` contra schema real. |
| Funcionalidades | Portal público completo, autenticação Forms, autorização por perfil, CRUD de 11 entidades, orientações, destaques, financiamentos, relatórios, auditoria e tratamento de erros SQL. |
| Pontos fortes | Sistema funcional de ponta a ponta, identidade visual profissional, 83 testes de integração, banco com PK/FK/CHECK/triggers/views, documentação acadêmica extensa. |
| Problemas encontrados | Target `4.8.1` sem targeting pack na máquina de validação; apenas 22 destaques para 6 pesquisadores (regra do PDF pede 5 por perfil); tabelas administrativas sem dica de rolagem no mobile; overflow horizontal no cabeçalho autenticado em 390 px; ausência de testes E2E. |
| Testes | 83/83 testes de integração aprovados após retarget. |

### 1.3 Conclusão do diagnóstico

B é a base correta para a **Entrega 2** porque já implementa persistência, camadas, CRUD, segurança e relatórios. A não deve ser descartado: seu **modelo de invariantes** e sua **experiência de navegação em memória** são a base da **Entrega 1** e inspiraram regras incorporadas ao B.

A consolidação, portanto, tem duas frentes:

1. **Entrega 1:** projeto A corrigido, executado e evoluído com filtros, painel de ciclo de vida/Session e identidade visual alinhada ao B.
2. **Entrega 2:** projeto B evoluído com as invariantes de A, curadoria de cinco destaques, melhorias de UI/acessibilidade e testes E2E.

---

## 2. Matriz comparativa

| Elemento | Repositório A | Repositório B | Decisão |
|---|---|---|---|
| Dashboard | Página inicial simples com cards e aviso de memória; painel de ciclo de vida adicionado na consolidação. | Dashboard administrativo com KPIs, projetos recentes, alertas de integridade, auditoria e diagnóstico de Web Forms. | **Manter B**; incorporar ao A o painel de ciclo de vida para a Parte 1. |
| Login | Inexistente. | Forms Authentication, PBKDF2-HMAC-SHA256, bloqueio por tentativas, perfis e proteção de rotas. | **Manter B** (Parte 2); A permanece sem login por escopo da Parte 1. |
| Navegação | Master Page com três links e item ativo. | Master Page pública + Master aninhada administrativa + sidebar por perfil. | **Consolidar B** e aplicar a paleta/identidade ao A. |
| Banco de dados | Sem banco; `EstadoPortal` em Session. | SQL Server LocalDB, 12 tabelas, FKs, CHECKs, índices filtrados, triggers e 12 views. | **Manter B**; Session permanece no A como evidência da Parte 1. |
| Modelo de domínio | Agregado com invariantes fortes (5 artigos, coordenação única, vínculos obrigatórios). | Entidades + validações de serviço + constraints/triggers no banco. | **Consolidar**: invariantes de A viram regras/alertas no B. |
| Destaques | Exatamente 5 por membro. | Até 5; seed com 22 no total. | **Adotar 5 por perfil** no seed e em alertas; manter bloqueio do sexto. |
| Interface | CSS local, paleta verde, simples e acessível. | Design system navy/teal/gold, Bootstrap local, fontes vendorizadas, componentes ricos. | **Manter identidade B**; usar acessibilidade e estrutura semântica de A. |
| Responsividade | Boa em 390–1920 px. | Boa, mas com overflow autenticado em 390 px e tabelas sem dica. | **Corrigir B** e validar nas quatro resoluções. |
| Testes | 105 verificações de domínio/aplicação; nenhum E2E. | 83 testes de integração; nenhum E2E. | **84 integração + 14 E2E no B**; **105 + 7 E2E no A**. |
| Documentação | Requisitos, arquitetura, pendências e validação. | 15 documentos acadêmicos, diagramas e manuais. | **B como base**; adicionar plano de merge, relatório de testes e manifesto. |
| Entregas | Base natural da Parte 1. | Base natural da Parte 2. | **A = Entrega 1; B = Entrega 2.** |

---

## 3. Funcionalidades aproveitadas e descartadas

### 3.1 Aproveitadas de A

- Invariante de **exatamente cinco artigos por membro**, agora refletida no seed, na view de alertas e no perfil público.
- Invariante de **todo estudante vinculado a projeto e orientação**, ampliada para estudantes concluídos na view de integridade.
- Invariante de **coordenação única por projeto** (já existente no B via FK/trigger).
- Invariante de **orientador principal pesquisador cadastrado** e **coorientador externo sem cadastro** (já existente no B).
- Estrutura semântica, textos alternativos, foco visível e navegação por teclado.
- Painel de ciclo de vida/`IsPostBack`/ViewState/Session, incorporado ao A e usado como evidência da Parte 1.

### 3.2 Aproveitadas de B

- Arquitetura em camadas e composição `AppServices`.
- Banco relacional, scripts versionados, triggers, views e dados de demonstração.
- Autenticação, autorização, auditoria, CRUD, relatórios e tratamento de erros.
- Design system, componentes, responsividade e assets locais.
- Documentação acadêmica, diagramas e manuais.

### 3.3 Descartadas / não incorporadas

| Item | Motivo |
|---|---|
| Login e banco no projeto A | Fora do escopo da Parte 1; o PDF pede o esqueleto em memória antes do banco. |
| CRUD em memória no A | A Parte 1 pede navegação/consulta; CRUD pertence à Parte 2. |
| CSS verde original do A | Substituído pela paleta consolidada navy/teal/gold para continuidade visual. |
| Estrutura de um único projeto do A | O B usa camadas, exigidas pela rubrica da Parte 2. |
| Dados fictícios duplicados | A massa do A foi mantida apenas na Entrega 1; o B usa o seed SQL consolidado. |

---

## 4. Arquitetura final

### 4.1 Entrega 2 (B)

```text
GPFA.Portal (Web Forms)
        │
        ▼
GPFA.Business (regras, validações, autorização)
        │
        ▼
GPFA.Data (ADO.NET, repositórios, SQL parametrizado)
        │
        ▼
GPFA.Models (entidades, DTOs, exceções)
```

- `GPFA.Tests` cobre serviços, repositórios, constraints, triggers e views contra `GPFA_Portal_Test`.
- `tests/e2e` cobre fluxos reais no IIS Express com Playwright.
- `database/` contém a evolução do schema e o script `05-consolidacao-destaques.sql`.
- `docs/` contém requisitos, modelagem, manuais, decisões, plano de merge, relatório de testes e manifesto.

### 4.2 Entrega 1 (A)

```text
PortalGpfa.Web
  Dominio/          entidades + agregado EstadoPortal + invariantes
  Aplicacao/        ConsultasPortal (leitura)
  Infraestrutura/   CargaPortalFicticio (seed determinístico)
  Conteudo/         CSS e avatares locais
  *.aspx            Master Page, diretório, perfis, projetos, detalhe
  SessaoPortal.cs   ponto único de acesso à Session InProc
verificacoes/       harness de domínio/aplicação
tests/e2e/          Playwright (7 testes)
```

---

## 5. Estratégia de integração

1. Criar a branch `feature/merge-portal-gpfa` a partir de `main`.
2. Retarget do B de `4.8.1` para `4.8` (targeting pack disponível no ambiente).
3. Corrigir o A (`Rotulos.cs`, CSS no `<head>`, designer) e executá-lo no IIS Express.
4. Adicionar ao B a curadoria de 5 destaques e a view de integridade ampliada.
5. Corrigir responsividade do B (cabeçalho autenticado, tabelas, Sobre).
6. Adicionar testes E2E e evidências.
7. Documentar decisões, testes e entregas.
8. Empacotar as duas entregas e validar os ZIPs.

## 6. Conflitos e riscos

| Risco | Tratamento |
|---|---|
| Diferença de target `4.8.1` × `4.8` | Retarget documentado; `4.8` é compatível com VS 2022 e com o PDF. |
| Regra de 5 destaques × usabilidade | Seed com 5 por perfil, bloqueio do sexto e alerta para perfis incompletos; o cadastro novo pode começar incompleto. |
| Dados de teste residuais | Testes de integração recriam `GPFA_Portal_Test`; E2E criam e excluem registros com sufixo único. |
| Push no GitHub | Credencial local sem permissão (403); commits ficam locais e o PR é preparado em `docs/PULL_REQUEST.md`. |
| Sessão InProc | Documentada como limitação; reinício do pool exige novo login. |

## 7. Migração de banco

- Bases existentes: executar `database/05-consolidacao-destaques.sql` (idempotente).
- Bases novas: `scripts/Setup-Database.ps1 -Recreate` executa `03-seed.sql` e `05-consolidacao-destaques.sql`.
- Testes: `TestDatabase` executa a mesma sequência, incluindo o script 05.
- Nenhuma coluna foi removida; `vw_PesquisadorResumo` ganhou `QtdDestaques`.

## 8. Estratégia de testes

- **Integração:** 84 testes MSTest contra schema real.
- **E2E:** 14 testes Playwright no B (público, autenticação, permissões, CRUD, financiamento, responsividade).
- **Parte 1:** 105 verificações de domínio + 7 testes E2E no A.
- **Responsividade:** 1920×1080, 1366×768, 768×1024 e 390×844.
- **Evidências:** capturas em `docs/evidencias/` e `Parte 1/evidencias/`.

## 9. Rastreabilidade com o PDF

| Exigência do PDF | Onde foi atendida |
|---|---|
| Vitrine de membros e perfis | B: `Pesquisadores.aspx`, `Pesquisador.aspx`; A: `Membros.aspx`, `PerfilMembro.aspx`. |
| Formação, mini-bio, foto e links | B: perfil público; A: perfil em memória. |
| 5 artigos de destaque | B: seed + `DestaquePublicacao` + alerta + perfil; A: invariante de domínio. |
| Projetos em andamento/concluídos e verba | B: `Projetos.aspx`, `Projeto.aspx`, financiamentos; A: cards + detalhe. |
| Estudante vinculado a projeto | B: FK/trigger + serviço; A: `EstadoPortal`. |
| Orientandos atuais/passados | B: `Orientacao` + views + perfil; A: listas separadas. |
| Coordenação única | B: `Projeto.CoordenadorId` + trigger; A: `Projeto.Coordenador`. |
| Orientador principal pesquisador | B: FK + índice filtrado; A: validação do agregado. |
| Coorientador externo livre | B: `CoorientadoresExternos`; A: `Coorientador.Externo`. |
| CRUD + SQL parametrizado + erros | B: repositórios/serviços + `SqlErrorTranslator` + E2E. |
| Relatórios de financiamento | B: `Relatorios.aspx` + views + testes. |
| Parte 1 em memória | A corrigido e executado; painel de Session/ViewState. |
