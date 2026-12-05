# Portal GPFA — Parte 2

Trabalho final da disciplina **Programação Web**. Esta pasta contém a nova Parte 2, uma evolução da Parte 1 entregue e testada no Windows.

## Origem da base

- A base é o conteúdo da Parte 1 entregue em 02/12/2026, correspondente ao ZIP `PortalGPFA-Parte1-2026-12-02.zip`. A solução copiada é `Parte 1/portal-gpfa`.
- O schema, as views, o seed fictício e a conferência de integridade estão implementados em `database/` como scripts. Nenhum script SQL foi executado neste ambiente.
- A implementação anterior da Parte 2 foi descartada como base. Sua cópia local foi preservada fora do conteúdo versionado; ela não integra esta solução nem o pacote de entrega.

## Integrantes do grupo

- RENAN ALVES TAVARES
- GABRIEL MARTINS ALVES
- VANESSA RODRIGUES DE OLIVEIRA
- VANUSA RODRIGUES DE OLIVEIRA
- MARCELO FIUZA PEREIRA

## Estrutura atual

```text
Parte 2/
├── LEIA-ME.md
├── PortalGpfa.sln
├── PortalGpfa.Web/
│   ├── PortalGpfa.Web.csproj
│   ├── Web.config
│   ├── Site.Master
│   ├── *.aspx
│   ├── Manutencao/     telas de cadastro, edição, destaques e publicações
│   ├── Dados/          conexão ADO.NET, repositórios e mapeamento
│   ├── Aplicacao/      serviços de leitura/escrita e mensagens
│   ├── Dominio/        entidades, invariantes e modelos de manutenção
│   └── Conteudo/       CSS e imagens
├── database/
│   ├── 00-create-database.sql
│   ├── 01-schema.sql
│   ├── 02-views.sql
│   ├── 03-seed.sql
│   ├── 04-verificar-integridade.sql
│   └── README.md
├── scripts/
│   └── Preparar-Bancos.ps1   preparação segura dos quatro bancos
├── tests/
│   ├── README.md
│   ├── GPFA.IntegrationTests/
│   │   ├── GPFA.IntegrationTests.csproj
│   │   ├── App.config
│   │   ├── TestBanco.cs
│   │   ├── ProjetoServicoTests.cs
│   │   └── RelatorioConsultasTests.cs
│   └── sql/
│       ├── 01-schema-tests.sql
│       ├── 02-fluxos-manutencao.sql
│       └── 03-fluxos-projetos.sql
└── docs/
    ├── 00-origem-estrutura-e-escopo.md
    ├── 01-modelo-relacional-revisado.md
    ├── 02-decisoes-de-integridade-e-transacoes.md
    └── 03-validacao-windows-b8.md   guia único de validação no Windows
```

- Solução: `PortalGpfa.sln`
- Projeto Web: `PortalGpfa.Web/PortalGpfa.Web.csproj`
- A solução, o projeto e os namespaces foram preservados da Parte 1.

## Estado da implementação

| Etapa | Conteúdo | Situação |
|---|---|---|
| B0 | Preservação e conferência de hashes | Concluída |
| B1 | Organização da nova Parte 2 e remoção da Parte 2 antiga do conteúdo versionado | Concluída |
| B2A | Schema, restrições e triggers | Implementado em scripts; execução SQL pendente |
| B2B | Views de apoio e relatório | Implementado em scripts; execução SQL pendente |
| B3 | Seed, integridade e testes SQL | Implementado em scripts; execução SQL pendente |
| B4 | Dados ADO.NET, leitura e páginas públicas | **Concluído em código**; validação Web Forms/SQL pendente |
| B5 | Manutenção de membros, publicações e destaques | **Concluído em código**; validação Web Forms/SQL pendente |
| B6 | Projetos, coordenação, participação, estudantes e financiamentos | **Concluído em código**; validação Web Forms/SQL/execução dos testes C# pendente |
| B7 | Relatórios de financiamento por projeto e pesquisador e destaques | **Concluído em código**; validação Web Forms/SQL/testes C# pendente |
| B8 | Testes no Windows, regressão e pacote | Roteiro e script preparados; execução no Windows pendente |

### B4 — leitura pública pelo banco

- A camada `Dados` usa ADO.NET, consultas parametrizadas, descarte de conexões/comandos/leitores e tratamento de `DBNull`, `BIT`, `INT`, `SMALLINT` e `DECIMAL`.
- `Aplicacao/ConsultasPortal` é o serviço de leitura usado pelas páginas; o code-behind não contém SQL.
- `Default.aspx`, `Membros.aspx`, `PerfilMembro.aspx`, `Projetos.aspx` e `ProjetoDetalhe.aspx` foram integrados ao banco.
- Todas as consultas públicas aplicam `Publicado = 1` a membros, coordenadores, participantes, orientadores e estudantes. O acesso direto a perfil ou projeto não publicado retorna “não encontrado”.
- Orientações principais e coorientações são consultadas separadamente; coorientador interno só aparece se estiver publicado, e o externo é exibido pelo nome.
- Valores monetários usam `decimal`, formatação `pt-BR` com duas casas e a distinção entre financiamento ausente (`NULL`, “Sem financiamento informado”) e valor existente.
- Não há fallback para a carga fictícia em memória da Parte 1. Se o banco estiver indisponível, as páginas exibem uma mensagem amigável e não expõem detalhes técnicos.
- `Session` não armazena dados permanentes. `ViewState` é usado apenas para o contador de postback e para os filtros temporários da interface.

### B5 — manutenção de membros, publicações e destaques

A área `Manutencao/` foi criada com navegação no cabeçalho do portal. Ela é destinada à demonstração acadêmica local e **não possui autenticação nem controle de acesso**.

- `Manutencao/Default.aspx` — visão geral e fluxo recomendado.
- `Manutencao/Membros.aspx` — listar, publicar/despublicar e excluir membros.
- `Manutencao/MembroForm.aspx` — criar/editar dados comuns, subtipo, projetos, orientação, histórico e coorientadores; o tipo é imutável após o cadastro.
- `Manutencao/Publicacoes.aspx` — listar e excluir publicações, com indicação de destaques.
- `Manutencao/PublicacaoForm.aspx` — criar/editar publicação e seus autores.
- `Manutencao/Destaques.aspx` — selecionar exatamente cinco publicações de autoria do membro, salvar/publicar ou limpar os destaques para voltar à preparação.

Regras implementadas:

- criação sempre em preparação; publicar exige cinco destaques e vínculos acadêmicos válidos;
- estudante precisa de ao menos um projeto; ativo tem uma orientação principal atual; concluído mantém histórico e nenhuma orientação atual;
- troca de orientador encerra a atual e reativa/insere a nova; conclusão encerra a orientação antes de alterar a situação;
- substituição de projeto insere o novo vínculo antes de remover o antigo;
- coorientadores internos precisam ser pesquisadores publicados; externos são mantidos por nome;
- os vínculos de estudante com projetos são mantidos pelo B5; coordenação e participação de pesquisadores em projetos foram implementadas no B6;
- remoção de autoria usada em destaque e exclusão de publicação destacada são bloqueadas com mensagem;
- exclusão de membro é bloqueada quando há vínculos; destaques podem ser limpos pela tela de destaques, e estudantes sem autoria/destaques usam a exclusão completa transacional com `EmExclusao`, removendo apenas suas próprias relações;
- despublicar pesquisador é bloqueado se ele coordena/participa de projeto, orienta ou é coorientador interno. Assim, ocultar um pesquisador não faz projetos públicos desaparecerem silenciosamente; a transferência de coordenação/participação foi implementada no B6.

A camada de escrita usa `ContextoBanco` com uma conexão e uma `SqlTransaction` por caso de uso. Os repositórios não confirmam transações; `ExecucaoTransacao` garante commit ou rollback integral. Erros de integridade são traduzidos em mensagens de negócio, e falhas de conexão/ambiente em mensagem genérica.

### B6 — projetos e financiamentos

A área `Manutencao/` agora inclui:

- `Manutencao/Projetos.aspx` — listagem, filtros, exclusão bloqueada por vínculos.
- `Manutencao/ProjetoForm.aspx` — cadastro/edição de título, descrição, situação, coordenação, participantes, estudantes e financiamentos.

Regras implementadas:

- exatamente um coordenador pesquisador publicado; participantes também precisam ser publicados;
- coordenador não é gravado em `ParticipacaoProjeto`;
- troca de coordenador é explícita e transacional. Se o novo coordenador já for participante, o formulário exige a confirmação de remoção da participação; incluir o coordenador anterior como participante é uma escolha separada;
- a ordem respeita os triggers: remove a participação do novo coordenador, atualiza o coordenador, sincroniza os demais participantes e só então insere o coordenador anterior, quando solicitado;
- estudantes são sincronizados pelo mesmo repositório/regra do B5 e pelo trigger de último projeto. A remoção do último projeto é bloqueada antes de qualquer exclusão; substituições inserem o novo vínculo antes de remover o antigo;
- remover um estudante do projeto não exclui o estudante nem suas orientações;
- exclusão de projeto é bloqueada enquanto houver participantes, estudantes ou financiamentos, com mensagem sobre os vínculos;
- financiamentos são administrados dentro do projeto: fonte, valor decimal positivo, edição e exclusão. A entrada é interpretada em pt-BR, limitada a duas casas e ao `DECIMAL(18,2)`; não há arredondamento silencioso;
- mesma fonte e valores iguais são permitidos; não há regra de unicidade por fonte/valor;
- totais vêm de `vw_ProjetoTotal`/soma dos registros, sem multiplicação por joins;
- ausência de financiamento é exibida como “Sem financiamento informado”;
- a página pública de projeto lista os financiamentos e o total; `Default.aspx`, `Projetos.aspx` e os perfis refletem as alterações;
- a verba por pesquisador é derivada da coordenação atual no B7; participação não atribui verba.

### B7 — relatórios de financiamento, verba por pesquisador e destaques

`Manutencao/Relatorios.aspx` foi adicionada à navegação e reúne:

- **Financiamento por projeto:** projeto, situação, coordenador, quantidade de financiamentos e total captado.
- Filtro por situação; o total dos resultados exibidos é mostrado separadamente do total geral do portal. O mesmo filtro é aplicado ao relatório de verba por pesquisador.
- Projetos sem financiamento aparecem com “Sem financiamento informado”.
- **Verba captada em projetos sob sua coordenação:** nome do pesquisador, quantidade de projetos coordenados, quantidade com financiamento, total dos financiamentos e links para os projetos. Todos os pesquisadores cadastrados aparecem, inclusive os que estão em preparação; esse estado é identificado.
- **Artigos de destaque:** lista leve de membros publicados, seleção de um membro e apresentação dos cinco destaques com título, veículo, ano e link.
- Acesso direto por `membroId` só encontra membros publicados; membros em preparação não são expostos no relatório de destaques.
- Perfil publicado com quantidade diferente de cinco destaques é tratado como inconsistência explícita, com mensagem e link para a manutenção; nenhum dado é completado automaticamente.
- Links externos são validados antes de serem exibidos.

**Decisão do grupo para a verba por pesquisador:** a soma dos financiamentos dos projetos em que o pesquisador é o **coordenador atualmente cadastrado**, incluindo projetos em andamento e concluídos. Participação sem coordenação não atribui verba; não há rateio, valor fixo ou inferência de histórico. A transferência de coordenação transfere o total do projeto. Essa é uma interpretação do grupo para o enunciado, **não uma definição atribuída ao professor**. A decisão completa está em `docs/02-decisoes-de-integridade-e-transacoes.md`.

Para o seed atual: Ana R$ 120.000,00; Bruno R$ 85.000,00; Carla com projeto concluído sem financiamento informado; total R$ 205.000,00. Esses valores são expectativas de teste da carga fictícia, não constantes da aplicação.

### Verificações desta etapa

- Inspeção estática dos scripts SQL e das consultas em relação ao schema e às views reais, incluindo as operações de escrita do B5 e do B6.
- Compilação C# de todos os arquivos C# do projeto contra as referências do .NET Framework **4.8.1**: **0 erros e 0 avisos**.
- Compilação C# isolada do projeto `tests/GPFA.IntegrationTests` contra o projeto Web e as referências do MSTest: **0 erros e 0 avisos**.
- **Ressalva de alvo:** o projeto declara `v4.8` e `LangVersion 7.3`; como só havia referências 4.8.1 disponíveis, a compilação não comprova sozinha a compatibilidade com o alvo exato .NET Framework 4.8.
- `MultipleActiveResultSets=True` foi removido da cadeia de conexão. As leituras encerram cada `SqlDataReader` antes da próxima consulta e a escrita usa comandos sequenciais na mesma transação.
- Nenhum banco foi criado, nenhum script SQL foi executado e nenhum teste SQL foi aprovado.
- O build Web Forms, a execução no IIS Express, as consultas reais e os testes de navegador continuam dependentes de ambiente Windows com SQL Server/LocalDB. Não foi possível executar a aplicação neste ambiente Linux.
- Os testes `01-schema-tests.sql`, `02-fluxos-manutencao.sql` e `03-fluxos-projetos.sql` estão preparados. O terceiro cobre coordenação, participação, estudantes, financiamentos, exclusão de projeto e rollback.
- O projeto `tests/GPFA.IntegrationTests` foi preparado para exercitar `ProjetoServico` e `RelatorioConsultas` contra `GPFA_Portal_Parte2_Test_B6`; os arquivos C# compilam, mas os testes **não foram executados**.
- Os testes de relatório cobrem projeto sem financiamento, vários financiamentos, centavos, total geral/filtrado sem duplicação, destaques de membro publicado e ausência de membro em preparação.
- Os testes de verba por pesquisador cobrem coordenação atual, pesquisador sem projetos, projeto sem financiamento, projetos concluídos, vários projetos/financiamentos, participante sem atribuição, transferência de coordenação e igualdade entre a soma por coordenador e o total filtrado.
- B8: o guia único `docs/03-validacao-windows-b8.md` e o script `scripts/Preparar-Bancos.ps1` foram criados e conferidos estaticamente; nenhum banco, build Web Forms ou teste real foi executado nesta etapa.

### Revisão final de 05/12/2026

- Corrigida a configuração transacional da camada `Dados`: `ContextoBanco` agora executa `SET XACT_ABORT ON` antes de abrir a transação e o rollback não mascara a exceção original quando o SQL Server já encerrou a transação.
- Corrigido o tratamento de identificadores inválidos nos formulários de membro, publicação e projeto: um `id` presente e inválido deixa de ser interpretado como cadastro novo e exibe mensagem.
- Corrigido o link do relatório de destaques inconsistente para abrir a tela de destaques do membro, que é a tela capaz de corrigir a quantidade.
- Configurado `customErrors` para não expor detalhes técnicos em erros não tratados; o modo de depuração do `Web.config` foi desativado.
- Revisadas as explicações de exclusão de estudante, filtros de rascunhos, filtros financeiros, transações e a conferência SQL; a documentação agora descreve o comportamento implementado.
- Recompilados isoladamente o projeto Web e o projeto de testes em .NET Framework 4.8.1, com 0 erros e 0 avisos, sem executar SQL Server, IIS Express ou navegador.
- Não há suíte E2E versionada na Parte 2; a verificação de navegador permanece manual no roteiro B8 e não foi executada nesta revisão.

## Como validar no Windows

O roteiro único de validação está em `docs/03-validacao-windows-b8.md`. Ele contém, na ordem:

1. pré-requisitos da aplicação e dos testes;
2. preparação segura dos quatro bancos pelo script `scripts/Preparar-Bancos.ps1`;
3. compilação com MSBuild;
4. testes SQL e testes C#;
5. execução no IIS Express;
6. verificação manual com campos para registrar aprovado/falhou.

O script recebe explicitamente servidor e nomes de banco, recusa bancos existentes, não usa senhas, não remove bancos parcialmente criados e grava log em `logs/`. O guia usa nomes distintos para demonstração, schema SQL, fluxos SQL e testes C#.

**Limite atual:** a compilação C# foi verificada fora do Visual Studio, mas o build Web Forms, a execução no IIS Express, a criação do banco e a execução dos testes SQL/C# ainda não foram realizados. A falta de banco ou de ambiente Windows não impede a leitura do código, mas impede declarar a Parte 2 validada em execução.

## Pendências e próximo passo

- Executar o roteiro `docs/03-validacao-windows-b8.md` no Windows e preencher os resultados reais.
- Não declarar a aplicação validada em execução antes de os bancos, o build, os testes e a verificação manual serem executados.
- A versão publicada é uma revisão final de código, mas deve permanecer identificada como “revisão final — validação Windows pendente” até a execução real.

## Escopo previsto

- Banco relacional em SQL Server/LocalDB.
- CRUD de membros, publicações, projetos, vínculos acadêmicos e financiamentos.
- Relatórios de verba por projeto, verba por pesquisador e cinco artigos de destaque por membro.
- Manutenção da identidade visual e do comportamento Web Forms da Parte 1.
- Sem autenticação, perfis de acesso, upload, exportação, API ou integrações externas.

## Dados fictícios

Todos os nomes, perfis, artigos, projetos, valores e links `example.org` são fictícios e destinados à avaliação acadêmica. Os avatares SVG são representações ilustrativas, não fotografias reais.
