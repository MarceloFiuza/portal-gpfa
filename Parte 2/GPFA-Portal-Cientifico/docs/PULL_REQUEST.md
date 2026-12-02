# Pull Request — consolidação do Portal GPFA

> **Status local:** as alterações estão commitadas na branch `feature/merge-portal-gpfa`.
> O push para `origin` foi bloqueado com **HTTP 403** para a credencial disponível
> (`vanessarodrigues5307`). Abra este PR após autenticar com uma conta que tenha
> permissão de escrita no repositório `Renan2004a/GPFA-Portal-Cientifico`.

## Título sugerido

`feat: consolida portal GPFA com regras do repositório de referência e testes E2E`

## Resumo

Consolida o Portal GPFA a partir da análise dos repositórios
`MarceloFiuza/portal-gpfa` (Parte 1 em memória) e
`Renan2004a/GPFA-Portal-Cientifico` (Parte 2), preservando a arquitetura em
camadas e a identidade visual do destino.

## Principais alterações

- Retarget de .NET Framework 4.8.1 para 4.8, compatível com o ambiente de validação (VS 2022).
- Curadoria de **exatamente cinco destaques por pesquisador** no seed, com script de migração idempotente `database/05-consolidacao-destaques.sql`.
- `vw_PesquisadorResumo` passa a expor `QtdDestaques`; perfil público exibe “5 de 5”.
- `vw_AlertasIntegridade` passa a sinalizar:
  - estudante sem vínculo histórico com projeto;
  - estudante sem orientação registrada;
  - pesquisador com produção suficiente e menos de 5 destaques;
  - publicação sem autor.
- Melhorias de UI/acessibilidade:
  - dica de rolagem horizontal e região focável nas tabelas administrativas;
  - correção do overflow do cabeçalho autenticado em 390 px;
  - correção do overflow da página Sobre em 768 px;
  - logout acessível no mobile (ícone com rótulo oculto);
  - contador de destaques no perfil e na listagem administrativa.
- **14 testes E2E Playwright** em `tests/e2e` cobrindo portal, autenticação, permissões, CRUD, financiamento e responsividade.
- Documentação:
  - `docs/PLANO_DE_MERGE.md`;
  - `docs/RELATORIO_DE_TESTES.md`;
  - `docs/MANIFESTO_DAS_ENTREGAS.md`;
  - `docs/PULL_REQUEST.md`;
  - ADRs D-19 a D-24.
- Evidências em `docs/evidencias/` e capturas atualizadas em `docs/images/`.

## Testes executados

| Suíte | Resultado |
|---|---|
| Build `GPFA.sln` (MSBuild 17, .NET Framework 4.8) | 5/5 projetos |
| Integração MSTest | **84/84** |
| E2E Playwright | **14/14** |
| Responsividade (1920×1080, 1366×768, 768×1024, 390×844) | 0 overflow |

Comandos:

```powershell
dotnet test .\tests\GPFA.Tests\GPFA.Tests.csproj
cd .\tests\e2e
npm install
npx playwright test
```

## Banco de dados

- Nenhuma tabela removida.
- Nova coluna derivada `QtdDestaques` na view de pesquisadores.
- Novo script `05-consolidacao-destaques.sql` (idempotente).
- `Setup-Database.ps1` e `TestDatabase` executam o novo script.
- Seed agora com 16 publicações e 30 destaques (5 × 6 pesquisadores).

## Requisitos do PDF atendidos

- Vitrine de membros com formação, mini-bio, foto, links e 5 artigos.
- Projetos em andamento/concluídos com verba captada.
- Estudantes vinculados a projetos e orientações.
- Orientandos atuais e passados.
- Coordenação única por projeto.
- Orientador principal pesquisador cadastrado; coorientadores externos livres.
- CRUD com SQL parametrizado, tratamento de FK e permissões.
- Relatórios de financiamento por projeto, fonte e pesquisador.
- Parte 1 em memória corrigida e executável (Entrega 1 separada).

## Riscos e limitações

- Push/PR dependem de credencial com permissão de escrita.
- Sessão InProc (reinício do pool encerra a sessão).
- Sem upload de arquivos e sem autoatendimento de estudante (fora do escopo aprovado).
- Vídeo sem narração; roteiro disponível em `docs/demonstracao/ROTEIRO.md`.

## Checklist

- [x] Branch criada a partir de `main`.
- [x] Código compila.
- [x] 84 testes de integração aprovados.
- [x] 14 testes E2E aprovados.
- [x] Banco recriado e íntegro (0 alertas).
- [x] Documentação atualizada.
- [x] Evidências e vídeo gerados.
- [ ] Push para `origin` (bloqueado por permissão).
- [ ] PR aberto no GitHub.
