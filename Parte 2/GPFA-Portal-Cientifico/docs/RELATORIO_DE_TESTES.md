# Relatório de testes — Portal GPFA consolidado

**Data da execução:** 01/12/2026
**Ambiente:** Windows 10.0.26200 · Visual Studio Community 2022 17.14 · MSBuild 17.14.60 · .NET SDK 9.0.320 · SQL Server LocalDB 15.0.4382.1 · IIS Express · Google Chrome (Playwright, canal `chrome`)

> Todos os resultados abaixo foram obtidos executando a aplicação e o banco reais. Não há resultados simulados.

---

## 1. Resumo

| Suíte | Total | Aprovados | Reprovados | Observação |
|---|---:|---:|---:|---|
| Build da solução B (MSBuild) | 5 projetos | 5 | 0 | `GPFA.sln` em `Debug`, .NET Framework 4.8. |
| Testes de integração B (MSTest) | 84 | 84 | 0 | Banco `GPFA_Portal_Test` recriado por script. |
| Testes E2E B (Playwright) | 14 | 14 | 0 | IIS Express em `http://localhost:54321`. |
| Build da solução A (MSBuild) | 1 projeto Web | 1 | 0 | `PortalGpfa.sln` em `Debug`, .NET Framework 4.8. |
| Verificações de domínio A | 105 | 105 | 0 | `dotnet run` do harness `verificacoes/DominioAplicacao`. |
| Testes E2E A (Playwright) | 7 | 7 | 0 | IIS Express em `http://localhost:54322`. |
| **Total automatizado** | **210** | **210** | **0** | 84 + 14 + 105 + 7. |

---

## 2. Testes funcionais e de integração (B)

Comando:

```powershell
dotnet test .\tests\GPFA.Tests\GPFA.Tests.csproj -c Debug --no-build
```

Resultado:

```text
Aprovado! – Com falha: 0, Aprovado: 84, Ignorado: 0, Total: 84
```

Cobertura principal:

- CRUD de pesquisadores, estudantes, orientações, projetos, participações, publicações, destaques, financiamentos, fontes e usuários.
- RN01: estudante ativo sempre com projeto; bloqueio da remoção do último vínculo.
- RN02: orientandos atuais e passados separados.
- RN03: coordenação única; coordenador não duplicado em participações.
- RN04: orientador principal ativo e pesquisador cadastrado; índice único filtrado.
- RN05: limite de cinco destaques, autoria própria e posição única.
- RN06: financiamentos sem duplicidade; totais por projeto, fonte e pesquisador.
- Integridade referencial, CHECKs, triggers, views, SQL parametrizado e tratamento de `SqlException`.
- Autenticação, bloqueio por tentativas, perfis e escopo de coordenador.
- **Novo:** todos os seis pesquisadores de demonstração possuem exatamente cinco destaques.

---

## 3. Testes E2E (B)

Comando:

```powershell
cd .\tests\e2e
npm install
npx playwright test
```

Resultado final após a correção do logout mobile:

```text
14 passed (44.4s)
```

Casos executados:

| # | Caso | Resultado |
|---|---|---:|
| 1 | Página inicial, navegação principal e indicadores | Aprovado |
| 2 | Perfil de pesquisador com exatamente cinco destaques | Aprovado |
| 3 | Diretório de projetos filtrando por texto | Aprovado |
| 4 | Publicações com autoria, veículo e link de acesso | Aprovado |
| 5 | Layout responsivo sem rolagem horizontal (4 resoluções) | Aprovado |
| 6 | Rota administrativa sem sessão redireciona ao login | Aprovado |
| 7 | Credenciais inválidas exibem mensagem e não autenticam | Aprovado |
| 8 | Login, dashboard, mobile autenticado e logout | Aprovado |
| 9 | Pesquisador não acessa gestão nem usuários (403) | Aprovado |
| 10 | Coordenador gerencia projetos, mas não usuários e não exclui | Aprovado |
| 11 | Projeto: criar, consultar no portal, editar e excluir | Aprovado |
| 12 | Exclusão de projeto com vínculos bloqueada com mensagem de integridade | Aprovado |
| 13 | Pesquisador: criar, editar e excluir | Aprovado |
| 14 | Financiamento: criar, conferir total do projeto e excluir | Aprovado |

Evidências: `docs/evidencias/` (capturas em 1920×1080, 1366×768, 768×1024 e 390×844).

---

## 4. Testes da Entrega 1 (A)

### 4.1 Build e execução

```powershell
msbuild PortalGpfa.sln /t:Build /p:Configuration=Debug
iisexpress /path:...\PortalGpfa.Web /port:54322
```

- Build: aprovado após correção do `CS0119` em `Rotulos.cs`.
- Execução: IIS Express respondeu `HTTP 200` em `/Default.aspx`.
- CSS: link corrigido para `runat="server"`; nenhuma requisição 400/404 de asset.
- Identificadores inválidos: status `404` com mensagem amigável.

### 4.2 Harness de domínio

```powershell
dotnet run --project verificacoes\DominioAplicacao\PortalGpfa.Verificacoes.DominioAplicacao.csproj
```

Resultado:

```text
OK: 105 verificações de domínio e aplicação concluídas.
```

### 4.3 Playwright

```text
7 passed (12.7s)
```

Casos: indicadores/navegação; postback + ViewState + Session; filtro de membros; filtro de projetos por texto e situação; perfil com cinco artigos e orientandos separados; identificador inválido com 404; responsividade em quatro resoluções.

---

## 5. Testes de interface e responsividade

| Resolução | Páginas verificadas | Overflow horizontal | Resultado |
|---|---|---:|---:|
| 1920×1080 | Início, Pesquisadores, Projetos, Publicações, Sobre, Login, Admin | 0 px | Aprovado |
| 1366×768 | Idem | 0 px | Aprovado |
| 768×1024 | Idem | 0 px | Aprovado |
| 390×844 | Idem + cabeçalho autenticado + admin | 0 px | Aprovado |

Foram verificados: menu mobile, tabelas administrativas com rolagem horizontal e dica visual, formulários em coluna única, foco visível, textos alternativos e ausência de elementos sobrepostos.

---

## 6. Defeitos encontrados e correções

| # | Defeito | Origem | Correção | Evidência |
|---|---|---|---|---|
| 1 | `CS0119` em `Rotulos.SituacaoProjeto` (método com o mesmo nome do enum) | A | Qualificação `PortalGpfa.Web.Dominio.SituacaoProjeto` | Build A aprovado |
| 2 | CSS do A era renderizado como texto literal dentro de `<head runat="server">` | A | `link` com `runat="server"` e `~/` | Playwright sem erros de asset |
| 3 | Target 4.8.1 sem targeting pack na máquina | B | Retarget para 4.8 (Web, Models, Data, Business, Tests) | Build B aprovado |
| 4 | Apenas 22 destaques para 6 pesquisadores | B | Seed + script 05 com 5 por pesquisador; view de alerta | 6/6 perfis com 5; 84 testes |
| 5 | Controles novos sem campos no `.designer.cs` | B | Declaração de `pnlDestaquesIncompletos` e `litQtdDestaques` | Build B aprovado |
| 6 | Overflow de 14 px no cabeçalho autenticado em 390 px | B | Ajuste de marca, avatar, espaçamento e `overflow-x: clip` | Teste E2E mobile |
| 7 | Overflow de 4–8 px na página Sobre em 768 px | B | Ajuste do gutter `g-5` e clipping do `main` | E2E responsivo |
| 8 | Tabelas administrativas sem indicação de rolagem | B | Dica visual em mobile, `tabindex` e `aria-label` | Capturas mobile |
| 9 | Alerta de integridade contava pesquisadores de teste sem publicação | B | Regra de alerta exige ao menos 5 publicações e ≠ 5 destaques | 84 testes + 0 alertas no seed |
| 10 | Botão “Sair” oculto no mobile impedia encerrar a sessão | B | Botão de logout exibido como ícone em telas < 992 px | E2E de login/logout em 390 px |

---

## 7. Limitações e pendências

1. **Push no GitHub bloqueado:** a credencial disponível (`vanessarodrigues5307`) recebeu HTTP 403 no repositório `Renan2004a/GPFA-Portal-Cientifico`. Commits e PR estão preparados localmente; o envio depende de credencial com permissão de escrita ou aceite do convite.
2. **Session InProc:** reiniciar o pool do IIS Express encerra a sessão; comportamento esperado e documentado.
3. **Sem upload de imagens:** fotos são referenciadas por URL/caminho local, conforme decisão de escopo.
4. **Sem autoatendimento de estudante:** a gestão é feita por administrador/coordenador; o perfil do estudante é público.
5. **Vídeo:** gravado com Playwright em `docs/demonstracao/portal-gpfa-demo.mp4`, sem áudio narrativo; o roteiro está em `docs/demonstracao/ROTEIRO.md`.
6. **Dados fictícios:** nomes, projetos, publicações e valores não representam pessoas ou financiamentos reais.
