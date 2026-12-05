# Portal GPFA — Trabalho Final de Programação Web

Trabalho acadêmico da disciplina **Programação Web**, organizado em duas aplicações independentes do Portal GPFA. Todos os nomes, perfis, projetos, publicações e valores são fictícios.

## Integrantes do grupo

- RENAN ALVES TAVARES
- GABRIEL MARTINS ALVES
- VANESSA RODRIGUES DE OLIVEIRA
- VANUSA RODRIGUES DE OLIVEIRA
- MARCELO FIUZA PEREIRA

## Estrutura do repositório

```text
.
├── README.md
├── Parte 1/                         # entrega preservada
│   ├── LEIA-ME.md
│   ├── portal-gpfa/
│   └── evidencias/
├── Parte 2/                         # nova evolução
│   ├── LEIA-ME.md
│   ├── PortalGpfa.sln
│   ├── PortalGpfa.Web/
│   ├── database/
│   ├── scripts/                    # preparação segura dos bancos
│   ├── tests/
│   └── docs/
```

## Parte 1

- Solução: `Parte 1/portal-gpfa/PortalGpfa.sln`
- Documentação: `Parte 1/LEIA-ME.md`
- Situação: entrega preservada integralmente. A informação do grupo é que ela foi testada no Windows; a documentação histórica original foi mantida sem alteração.
- O conteúdo corresponde ao pacote entregue em 02/12/2026. Nenhum arquivo da Parte 1 foi modificado nesta organização.

## Parte 2

- Solução: `Parte 2/PortalGpfa.sln`
- Documentação: `Parte 2/LEIA-ME.md` e `Parte 2/docs/`
- Situação: **B4, B5, B6 e B7 implementados em código**. A leitura pública, a manutenção de membros, publicações, projetos, coordenação, estudantes e financiamentos e os relatórios de financiamento por projeto, verba por pesquisador e destaques usam ADO.NET e SQL Server/LocalDB.
- A verba por pesquisador segue a decisão do grupo: soma dos financiamentos dos projetos em que o pesquisador é o coordenador atualmente cadastrado, incluindo concluídos; participação não atribui verba e não há rateio nem histórico. A definição é uma interpretação do grupo para o enunciado, não uma definição atribuída ao professor.
- O schema, as views, o seed fictício e a conferência de integridade estão implementados em `Parte 2/database/`. O B8 tem roteiro único em `Parte 2/docs/03-validacao-windows-b8.md` e script de preparação em `Parte 2/scripts/Preparar-Bancos.ps1`. Nenhum script SQL foi executado; a validação das consultas, do Web Forms e do IIS Express permanece pendente.
- Revisão final de 05/12/2026: corrigidas a configuração transacional, a validação de IDs inválidos em formulários, o link de correção dos destaques e inconsistências documentais. O projeto Web e o projeto de testes foram recompilados isoladamente em .NET Framework 4.8.1; não houve execução em Windows, SQL Server ou IIS Express.
- A implementação anterior da Parte 2 foi descartada como base. Sua cópia local foi preservada fora do conteúdo versionado; ela não integra a solução ativa nem o pacote de entrega.

## Escopo previsto da Parte 2

- Banco relacional em SQL Server/LocalDB, com PKs, FKs, relações N:N e restrições.
- CRUD de membros, publicações, projetos, vínculos acadêmicos e financiamentos.
- Relatórios de verba por projeto, verba por pesquisador e cinco artigos de destaque por membro.
- Manutenção da identidade visual, das páginas e do comportamento Web Forms da Parte 1.
- Fora do escopo: autenticação, perfis de acesso, upload, exportação, API e integrações externas.

A regra de atribuição de verba por pesquisador está definida pelo grupo para esta implementação: coordenação atual do projeto. A decisão completa e suas consequências estão em `Parte 2/docs/02-decisoes-de-integridade-e-transacoes.md` e em `Parte 2/docs/00-origem-estrutura-e-escopo.md`.

## Documentação da Parte 2

- `Parte 2/LEIA-ME.md` — origem, escopo, estrutura, execução e estado atual da Parte 2.
- `Parte 2/docs/00-origem-estrutura-e-escopo.md` — base, organização e etapas.
- `Parte 2/docs/01-modelo-relacional-revisado.md` — modelo proposto e restrições.
- `Parte 2/docs/02-decisoes-de-integridade-e-transacoes.md` — fluxos de cadastro, vínculos, coordenação, destaques e transações.
- `Parte 2/docs/03-validacao-windows-b8.md` — guia único para executar bancos, build, testes, IIS Express e verificação manual no Windows.

## Situação das validações

- **Parte 1:** entregue e testada no Windows, conforme informação do grupo. Os documentos e as evidências originais foram preservados.
- **Parte 2:** estrutura, documentação, schema, views, seed, conferência, leitura pública ADO.NET, manutenção de membros/publicações/projetos/financiamentos e relatórios de financiamento por projeto, verba por pesquisador e destaques implementados. O B8 tem roteiro e script de preparação, mas o banco não foi criado, nenhum script SQL foi executado e a compilação Web Forms, a execução no IIS Express e os testes ainda dependem de ambiente Windows compatível. A compilação C# dos arquivos C# do projeto e dos testes de integração foi verificada com referências do .NET Framework 4.8.1; isso não comprova o alvo exato 4.8 nem a execução real.
- A validação da Parte 1 não valida a Parte 2. Nenhum resultado de teste foi inventado ou reutilizado.

## Dados fictícios

Nomes, perfis, artigos, projetos, financiamentos e links `example.org` são de demonstração. Os avatares SVG são representações ilustrativas, não fotografias reais.
