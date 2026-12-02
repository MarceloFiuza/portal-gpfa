# Relatório de testes — Parte 1 (evidência histórica)

> **Escopo:** este relatório registra a execução de **01/12/2026**, anterior às correções de 02/12/2026. Os números e resultados abaixo não devem ser lidos como validação da versão atual. A revisão atual e seus bloqueios estão em `RELATORIO_REVISAO_2026-12-02.md`.

**Data:** 01/12/2026
**Ambiente:** Windows 10.0.26200 · Visual Studio Community 2022 17.14 · MSBuild 17.14.60 · .NET SDK 9.0.320 · IIS Express · Google Chrome (Playwright, canal `chrome`)

> Resultados obtidos executando a aplicação real no IIS Express. Não há testes simulados.

## 1. Resumo

| Verificação | Total | Aprovados | Reprovados |
|---|---:|---:|---:|
| Build `PortalGpfa.sln` | 1 projeto | 1 | 0 |
| Execução das páginas | 11 rotas | 11 | 0 |
| Harness de domínio/aplicação | 105 | 105 | 0 |
| E2E Playwright | 7 | 7 | 0 |
| Responsividade | 4 resoluções | 4 | 0 |

## 2. Build e execução

```powershell
msbuild PortalGpfa.sln /t:Build /p:Configuration=Debug
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"$PWD\PortalGpfa.Web" /port:54322 /systray:false
```

- Build aprovado após a correção do `CS0119` em `Rotulos.cs`.
- `/Default.aspx` respondeu `HTTP 200`.
- Recursos locais (CSS, avatares, favicon) carregaram sem 400/404.
- Nenhum erro de JavaScript no console do navegador.

## 3. Harness de domínio

```powershell
dotnet run --project verificacoes\DominioAplicacao\PortalGpfa.Verificacoes.DominioAplicacao.csproj
```

```text
OK: 105 verificações de domínio e aplicação concluídas.
```

Cobre composição da massa, cardinalidades, orientações atuais/passadas, coorientação interna/externa, participações, consultas de `ConsultasPortal` e rejeição de estados inválidos.

## 4. E2E

```text
7 passed (12.7s)
```

| # | Caso | Resultado |
|---|---|---:|
| 1 | Página inicial, indicadores e navegação | Aprovado |
| 2 | Postback incrementa ViewState e recriação limpa a Session | Aprovado |
| 3 | Diretório de membros filtra por nome | Aprovado |
| 4 | Projetos filtram por texto e situação | Aprovado |
| 5 | Perfil com cinco artigos e orientandos separados | Aprovado |
| 6 | Identificador inválido exibe 404 e mensagem amigável | Aprovado |
| 7 | Responsividade sem rolagem horizontal | Aprovado |

## 5. Testes manuais complementares

| Teste | Resultado | Observação |
|---|---|---|
| Navegação Início → Membros → perfil → Projetos → detalhe | Aprovado | Links e item ativo corretos. |
| Perfil de estudante com coorientador externo (`id=4`) | Aprovado | Coorientação exibida como texto e interna com link. |
| Perfil apenas com orientação passada (`id=6`) | Aprovado | Rótulo “Passado”, sem “Atual”. |
| Perfil de técnico (`id=7`) | Aprovado | Aviso de ausência de relações. |
| Projeto concluído sem verba (`id=103`) | Aprovado | “Financiamento não informado”. |
| IDs `0`, `abc`, `999` | Aprovado | Status 404 e retorno. |
| Duas sessões isoladas | Aprovado | Cookies de sessão distintos. |
| Reinício do IIS Express | Aprovado | Carga recriada na próxima requisição. |

## 6. Defeitos encontrados e corrigidos

| Defeito | Correção |
|---|---|
| `CS0119` em `Rotulos.SituacaoProjeto` | Qualificação do enum `PortalGpfa.Web.Dominio.SituacaoProjeto`. |
| CSS renderizado como texto no `<head runat="server">` | `link` com `runat="server"` e caminho `~/`. |
| Ausência de controles de postback | Filtros em Membros/Projetos e painel de ciclo de vida. |
| Paleta distinta da Parte 2 | Variáveis CSS atualizadas para navy/teal/gold. |
| Favicon ausente (404) | Favicon SVG local e link no Master. |
| Novo controle sem designer | Campos adicionados em `Default.aspx.designer.cs`, `Membros.aspx.designer.cs` e `Projetos.aspx.designer.cs`. |

## 7. Limitações

1. **P06 (histórico):** na versão de 01/12/2026, o domínio não exigia orientador atual para todo estudante, pois não havia status de ex-aluno; aceitava estudante apenas com vínculo passado. A decisão de grupo de 02/12/2026 introduziu `Ativo`/`Concluido` e a regra de orientação atual; ver `PENDENCIAS.md` e `RELATORIO_REVISAO_2026-12-02.md`.
2. **P02:** não há rateio de verba por pesquisador nesta etapa (contexto da Parte 2).
3. **Escopo:** sem autenticação, banco, CRUD persistente ou relatórios — esses itens pertencem à Entrega 2.
4. **Harness:** o projeto de verificação usa `net9.0` apenas para execução local; o produto Web permanece em .NET Framework 4.8.

## 8. Evidências

- `evidencias/` — capturas em 1920×1080, 1366×768, 768×1024 e 390×844.
- `tests/e2e/` — especificações Playwright.
- `docs/VALIDACAO_WINDOWS.md` — roteiro reproduzível.
