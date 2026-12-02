# Portal GPFA — Trabalho Final de Programação Web

Trabalho acadêmico da disciplina **Programação Web**, organizado em duas aplicações independentes do Portal GPFA. Todos os nomes, perfis, projetos, publicações e valores são fictícios.

## Integrantes do grupo

- RENAN ALVES TAVARES
- GABRIEL MARTINS ALVES
- VANESSA RODRIGUES DE OLIVEIRA
- VANUSA RODRIGUES DE OLIVEIRA
- MARCELO FIUZA PEREIRA

## As duas partes

| Parte | Conteúdo | Documentação |
|---|---|---|
| **Parte 1** | Portal em memória com Master Page, controles de servidor, Data Binding, ViewState e Session. | [LEIA-ME da Parte 1](<Parte 1/LEIA-ME.md>) |
| **Parte 2** | Sistema consolidado com banco SQL Server/LocalDB, CRUD, autenticação, relatórios e testes. | [LEIA-ME da Parte 2](<Parte 2/LEIA-ME.md>) |

As partes devem ser abertas e executadas **separadamente**. Elas têm soluções, pré-requisitos e procedimentos próprios.

## Soluções

- Parte 1: `Parte 1/portal-gpfa/PortalGpfa.sln`
- Parte 2: `Parte 2/GPFA-Portal-Cientifico/GPFA.sln`

Consulte o LEIA-ME de cada parte para pré-requisitos, banco de dados, comandos de execução e testes.

## Situação real das validações

- **Parte 1:** o harness isolado foi executado com 122 verificações aprovadas em uma cópia com runtime .NET 10; a compilação C# dos code-behind/designers foi verificada em cópia isolada com referências do .NET Framework (0 erros, 0 avisos); a suíte E2E tem 15 casos descobertos, mas **não foi executada**. O build Web Forms, o IIS Express e a validação de navegador continuam pendentes de ambiente Windows.
- **Parte 2:** foi organizada a partir do material consolidado recebido. O relatório da própria Parte 2 documenta 84 testes de integração e 14 testes E2E, mas **esses testes não foram reexecutados nesta organização**. Ela depende de Windows, Visual Studio, SQL Server LocalDB e `sqlcmd`.

Nenhum script de criação, recriação ou exclusão de banco foi executado durante esta organização. A presença dos arquivos não comprova funcionamento em tempo de execução.

## Observação

Este repositório não inclui os ZIPs de entrega, backups, diretórios de build, dependências restauradas ou configurações pessoais de IDE. Os arquivos de código, banco, testes, documentação e evidências pertinentes foram preservados nas respectivas partes.
