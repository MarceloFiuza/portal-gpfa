# Origem, estrutura e escopo

## 1. Origem da base

- **Fonte canônica:** Parte 1 entregue em 02/12/2026, representada pelo ZIP `PortalGPFA-Parte1-2026-12-02.zip` e pela pasta `Parte 1/`.
- **Conferência:** o ZIP e a pasta `Parte 1/` deste repositório têm os mesmos 98 arquivos de conteúdo, com hashes coincidentes. A solução-base é `Parte 1/portal-gpfa`. Arquivos internos de trabalho não fazem parte do pacote entregue e não foram copiados.
- **Preservação:** a Parte 1 e o ZIP não foram alterados. O conteúdo da Parte 1 permanece disponível para consulta e para a entrega.
- **Parte 2 antiga:** foi descartada como base. Sua cópia local foi preservada fora do conteúdo versionado, com os hashes registrados localmente; ela não integra a solução ativa, os testes ou o pacote de entrega.
- **Nova Parte 2:** evolui a Parte 1 com solução, projeto e namespaces preservados. O B4 substituiu a leitura pública em memória por consultas ADO.NET; o B5 acrescentou a manutenção de membros, publicações, autoria e destaques; o B6 acrescentou projetos, coordenação, participação, estudantes e financiamentos; o B7 acrescentou os relatórios de financiamento por projeto, verba por pesquisador e destaques. A regra de verba por pesquisador é uma decisão do grupo, não uma definição do professor.

## 2. Estrutura das duas partes

```text
portal-gpfa/
├── README.md
├── Parte 1/
│   ├── LEIA-ME.md
│   ├── portal-gpfa/
│   └── evidencias/
├── Parte 2/
│   ├── LEIA-ME.md
│   ├── PortalGpfa.sln
│   ├── PortalGpfa.Web/
│   │   ├── Dados/
│   │   ├── Aplicacao/
│   │   └── Manutencao/
│   ├── database/
│   ├── scripts/
│   │   └── Preparar-Bancos.ps1
│   ├── tests/
│   │   ├── GPFA.IntegrationTests/
│   │   └── sql/
│   └── docs/
│       └── 03-validacao-windows-b8.md
```

As partes são aplicações independentes:

- **Parte 1:** solução `Parte 1/portal-gpfa/PortalGpfa.sln`, em memória, preservada como entrega.
- **Parte 2:** solução `Parte 2/PortalGpfa.sln`, evolução da Parte 1. A leitura pública e a manutenção de membros, publicações, projetos e financiamentos usam o banco por ADO.NET; os relatórios de financiamento por projeto, verba por pesquisador e cinco destaques estão implementados. A verba por pesquisador segue a decisão do grupo descrita na seção 7.

O material local da Parte 2 antiga é histórico. Não deve ser aberto como solução ativa, não deve ser referenciado pela Parte 2 e não deve entrar no pacote de entrega.

## 3. Escopo da Parte 2

Previsto:

- banco relacional em SQL Server/LocalDB;
- PKs, FKs, relações N:N e restrições;
- CRUD de membros, publicações, projetos, vínculos acadêmicos e financiamentos;
- relatórios de verba por projeto e por pesquisador;
- cinco artigos de destaque por membro;
- manutenção da identidade visual e do comportamento Web Forms da Parte 1.

Fora do escopo:

- autenticação e perfis de acesso;
- upload de imagens;
- exportação PDF/Excel;
- API, integrações externas, auditoria e dashboard;
- rateio de financiamento entre coordenador e participantes ou inferência de histórico de coordenação.

## 4. Etapas previstas

| Etapa | Conteúdo | Situação |
|---|---|---|
| B0 | Preservação e conferência de hashes | Concluída nesta preparação |
| B1 | Organização da nova Parte 2 e remoção da Parte 2 antiga do conteúdo versionado | Concluída nesta preparação |
| B2A | Schema, restrições e triggers | Implementado em scripts; execução SQL pendente |
| B2B | Views de apoio e relatório | Implementado em scripts; execução SQL pendente |
| B3 | Seed, integridade e script de preparação | Implementado em scripts; execução SQL pendente |
| B4 | Dados ADO.NET, serviços de leitura e páginas públicas | Concluído em código; validação Web Forms/SQL pendente |
| B5 | Manutenção de membros, publicações e destaques | Concluído em código; validação Web Forms/SQL pendente |
| B6 | Projetos, coordenação, participação, estudantes e financiamentos | Concluído em código; validação Web Forms/SQL/testes C# pendente |
| B7 | Relatórios de financiamento por projeto e pesquisador e destaques | Concluído em código; validação Web Forms/SQL/testes C# pendente |
| B8 | Testes no Windows, regressão e pacote | Roteiro, script e pacote candidato preparados; validação real no Windows pendente |

## 5. Matriz de requisitos e estado

| Requisito | Implementado em código | Verificado estaticamente | Executado e aprovado | Pendente de validação | Pendente de decisão |
|---|---|---|---|---|---|
| Banco relacional com PKs, FKs, N:N, CHECKs e triggers | Sim | Sim | Não | Sim (SQL Server) | Não |
| Views de leitura e seed fictício | Sim | Sim | Não | Sim (SQL Server) | Não |
| Camadas Web, Aplicação, Domínio e Dados com ADO.NET | Sim | Sim | Não | Sim (build Web Forms) | Não |
| Leitura pública e manutenção de membros/publicações | Sim | Sim | Não | Sim (IIS Express/SQL) | Não |
| Persistência e navegação Web Forms | Sim | Sim | Não | Sim (IIS Express) | Não |
| Manutenção de projetos, coordenação, participação e financiamentos | Sim | Sim | Não | Sim (IIS Express/SQL) | Não |
| Relatório de financiamento por projeto | Sim | Sim | Não | Sim (IIS Express/SQL) | Não |
| Relatório de cinco destaques por membro publicado | Sim | Sim | Não | Sim (IIS Express/SQL) | Não |
| Verba por pesquisador por coordenação atual | Sim | Sim | Não | Sim (IIS Express/SQL) | Não |
| Validação B8 (bancos, build, testes e IIS Express) | Parcial (roteiro/script preparados) | Sim (estática) | Não | Sim (Windows) | Não |

## 6. Dúvidas pendentes

- **Prazo:** o PDF registra “16/12/2026 11/12/2026” no mesmo campo. O planejamento adota a data mais curta (11/12) até confirmação; isso não altera regra de negócio.
- **Validação Windows:** o guia único `03-validacao-windows-b8.md` e o script `../scripts/Preparar-Bancos.ps1` estão preparados. O build Web Forms, a execução no IIS Express, o banco e os testes ainda dependem de ambiente Windows compatível; nenhum resultado foi declarado como obtido nesta etapa.

## 7. Decisão do grupo — verba por pesquisador

O PDF exige a verba captada por projeto e por pesquisador, mas não define a atribuição individual. O grupo adota, como interpretação do enunciado e **sem atribuir a definição ao professor**:

> A verba de um pesquisador é a soma dos financiamentos dos projetos em que ele é o coordenador atualmente cadastrado.

- Inclui projetos em andamento e concluídos.
- Participação sem coordenação não atribui verba.
- Não há rateio, valor fixo ou inferência de histórico de coordenação.
- Cada financiamento entra uma única vez no total do coordenador.
- Transferência de coordenação transfere a atribuição do total do projeto.
- O valor representa a responsabilidade atual pelos projetos, não a autoria pessoal dos recursos.

A tela identifica a seção como “Verba captada em projetos sob sua coordenação” e explica que se trata da soma dos financiamentos dos projetos atualmente coordenados, incluindo concluídos. A decisão completa está em `02-decisoes-de-integridade-e-transacoes.md`.
