# Decisões e pendências — Parte 1

Documento de apoio da Parte 1. A Parte 2 é contexto separado e não integra esta entrega.

## Resolvidas

### P01a — Escolha da stack

- **Decisão:** C# 7.3, .NET Framework 4.8, ASP.NET Web Forms no modelo Web Application, Visual Studio 2022, um projeto Web.
- **Situação:** resolvida em 22/11/2026.
- **Escopo:** Parte 1 em memória; sem banco, ORM ou CRUD persistente.

### P06 — Situação acadêmica e orientação principal

- **Decisão do grupo autorizada em 02/12/2026**, não um esclarecimento recebido do professor.
- `Estudante` possui `Situacao` (`Ativo`/`Concluido`) e `BolsistaIniciacaoCientifica`.
- Estudante ativo tem exatamente uma orientação principal atual, de pesquisador cadastrado.
- Estudante concluído pode permanecer no portal somente com orientação passada e não pode ter orientação atual.
- Diego e Elisa são ativos; Felipe é concluído e mantém o vínculo passado.
- A condição de bolsista de iniciação científica é separada do nível acadêmico; Diego é bolsista de graduação.
- **Limite:** não foram implementados processos de formatura, edição de situação, troca de orientador ou manutenção de históricos.

## Pendentes / contexto

### P01b — Validação no ambiente alvo

- **Situação:** pendente nesta revisão.
- O build Web Forms, a execução no IIS Express e os testes de navegador exigem Windows com Visual Studio 2022, .NET Framework 4.8 e IIS Express.
- A evidência histórica de 01/12/2026 está registrada em `RELATORIO_DE_TESTES.md`, mas não foi reproduzida nesta revisão em Linux.
- A cópia isolada do harness com runtime .NET 10 não valida o alvo `net9.0`, o build .NET Framework nem o comportamento Web Forms.

### P02 — Verba por pesquisador

- **Situação:** pertence à Parte 2; não implementada nesta entrega.
- A Parte 1 exibe a verba no nível do projeto; não há rateio por pesquisador.

### P07 — Execução dos testes desta revisão

- O harness revisado foi aprovado em cópia isolada com .NET 10 (122 verificações).
- A suíte E2E foi ampliada, mas depende de uma aplicação Web Forms em execução.
- Sem Windows/servidor Web Forms disponível, a execução E2E permanece bloqueada e não deve ser declarada aprovada.
