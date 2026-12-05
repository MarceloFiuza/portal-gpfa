# Testes da Parte 2

## 1. SQL

Os scripts ficam em `sql/` e só podem ser executados em bancos de teste com nome iniciado por `GPFA_Portal_Parte2_Test`.

- `01-schema-tests.sql`: schema, constraints e triggers. Requer `00-create-database.sql` e `01-schema.sql`.
- `02-fluxos-manutencao.sql`: fluxos do B5 usando o seed como cenário. Requer `00`, `01`, `02-views.sql` e `03-seed.sql`.
- `03-fluxos-projetos.sql`: coordenação, participação, estudantes e financiamentos do B6. Também requer o seed.

Comandos completos, preparação dos bancos e avisos de segurança estão no guia único `../docs/03-validacao-windows-b8.md` e no script `../scripts/Preparar-Bancos.ps1`.

**Situação SQL:** nenhum script foi executado neste ambiente Linux. Não há SQL Server/LocalDB, `sqlcmd` nem driver compatível; a execução real permanece pendente no Windows.

## 2. Integração dos serviços C#

O projeto `GPFA.IntegrationTests` referencia `PortalGpfa.Web` e usa MSTest. O `App.config` aponta para `GPFA_Portal_Parte2_Test_B6`, que deve ser preparado com `00`, `01`, `02-views.sql` e `03-seed.sql`.

Casos preparados em `ProjetoServicoTests.cs`:

- criação de projeto com coordenador, participantes e estudante;
- bloqueio de coordenador duplicado na participação;
- troca de coordenador para participante, com remoção explícita e inclusão do anterior;
- exclusão bloqueada por participantes, estudantes ou financiamentos e exclusão permitida sem vínculos;
- remoção do último projeto de estudante com rollback;
- adição/remoção de estudantes;
- financiamento com centavos, edição, exclusão, mesma fonte e total sem multiplicação;
- valores zero, negativos, com mais de duas casas e acima do limite;
- rollback de operação parcial.

Casos preparados em `RelatorioConsultasTests.cs`:

- projeto sem financiamento no relatório;
- vários financiamentos no mesmo projeto, com centavos;
- total geral e total filtrado por situação sem duplicação de participantes/estudantes;
- cinco destaques de membro publicado;
- membro em preparação ausente das consultas públicas por identificador;
- verba por coordenador atual: Ana R$ 120.000,00, Bruno R$ 85.000,00, Carla sem financiamento e total R$ 205.000,00 no seed;
- pesquisador sem projetos e pesquisador em preparação incluído no relatório;
- vários projetos e financiamentos com centavos para o mesmo coordenador;
- participante sem atribuição financeira;
- projetos concluídos incluídos no total;
- transferência de coordenação movendo o total do projeto;
- soma dos totais por coordenador igual ao total SQL com o mesmo filtro de situação.

**Situação C#:** os arquivos foram compilados isoladamente contra .NET Framework 4.8.1 e as referências do MSTest na revisão final de 05/12/2026; **os testes não foram executados**, pois não há SQL Server/Windows compatível neste ambiente. A compilação 4.8.1 é verificação parcial, não prova do alvo exato 4.8 nem da integração real. A Parte 2 não possui suíte E2E versionada; a verificação de navegador é manual no roteiro B8.

## 3. Integração Web Forms

O roteiro manual único, com preparação dos bancos, execução no IIS Express e campos para registrar aprovado/falhou, está em `../docs/03-validacao-windows-b8.md` (seções F e G). Ele cobre:

- páginas públicas, sete perfis, cinco destaques e relações acadêmicas;
- filtros, IDs inválidos, perfis em preparação e perfis publicados inconsistentes;
- criação de pesquisador/técnico, publicações, destaques e publicação;
- estudante com projeto e orientador, troca de orientador e conclusão;
- projeto, coordenação, participantes, estudantes e remoção do último projeto;
- financiamentos com centavos, edição, exclusão e totais por projeto/geral/filtrado;
- relatório de verba por pesquisador, com os valores esperados do seed e o mesmo filtro de situação;
- relatórios de destaques;
- exclusões permitidas e bloqueadas;
- persistência após nova sessão, indisponibilidade do banco, teclado e tela pequena.

**Situação:** roteiro preparado, não executado. A compilação C# não substitui a validação do Web Forms nem a execução no IIS Express.
