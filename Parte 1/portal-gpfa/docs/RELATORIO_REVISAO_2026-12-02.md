# Relatório da revisão — Parte 1 — 02/12/2026

Este relatório cobre apenas as correções e verificações desta revisão. A evidência de 01/12/2026 está em `RELATORIO_DE_TESTES.md` e não foi alterada para parecer resultado da versão nova.

## Ambiente desta revisão

- Ubuntu 24.04.5 LTS, kernel Linux 6.17.
- .NET SDK 10.0.115; não há runtime/targeting pack `net9.0` instalado.
- Sem Mono, MSBuild clássico, .NET Framework 4.8, IIS Express ou Windows utilizável.
- Node.js 22.23.3; npm 10.9.9; Google Chrome 156 instalado.
- A pasta do projeto não possui metadados Git.

## Correções implementadas

1. `Estudante` recebeu `Situacao` (`Ativo`/`Concluido`) e `BolsistaIniciacaoCientifica`, sem nova hierarquia de membros.
2. `EstadoPortal.ValidarOrientacoes` exige exatamente uma orientação atual para estudante ativo; concluído não pode ter orientação atual e mantém o histórico passado.
3. Diego é bolsista de iniciação científica na graduação; Elisa é ativa sem bolsa de IC; Felipe é concluído.
4. `Artigo` passou a exigir link http/https; os 35 links fictícios de exemplo foram preservados.
5. A busca de membros agora usa `Literal Mode="Encode"` e considera situação/bolsa na descrição pesquisável.
6. Mensagens de ausência de resultado foram separadas de diretório vazio; o foco do “Pular para o conteúdo” foi corrigido; espaçamentos do perfil foram ajustados.
7. Coorientador interno passou a ser link para o perfil; externo permanece texto.

## Verificações executadas

### Harness de domínio/aplicação — cópia isolada

O alvo original `net9.0` foi preservado no projeto entregue. Como esta máquina tem apenas .NET 10, copiei os arquivos reais de domínio, aplicação, infraestrutura e harness para uma cópia temporária fora da entrega, alterei **somente essa cópia** para `net10.0` e executei:

```text
dotnet run --project verificacoes/DominioAplicacao/PortalGpfa.Verificacoes.DominioAplicacao.csproj
```

Resultado:

```text
OK: 122 verificações de domínio e aplicação concluídas.
```

Cobriu, entre outras regras: estudante ativo sem orientação atual rejeitado; duas orientações atuais rejeitadas; orientação atual com pesquisador fora do estado rejeitada; concluído com orientação passada válido; concluído com orientação atual rejeitado; bolsa sem alterar o nível; artigo sem link/vazio rejeitado; vínculos com projetos e cinco artigos por membro.

**Limite:** a cópia com .NET 10 não executa o alvo `net9.0` e não valida .NET Framework 4.8 nem Web Forms.

### Compilação C# do projeto Web — cópia isolada

Copiei os arquivos `.cs` do projeto Web para uma cópia temporária fora da entrega, removi o `AssemblyInfo.cs` duplicado da cópia e compilei contra as reference assemblies .NET Framework 4.8.1 disponíveis no cache local:

```text
dotnet build PortalGpfa.Web.CompileCheck.csproj
Compilação com êxito. 0 Aviso(s), 0 Erro(s)
```

**Limite:** isso compila code-behind e designers C#, mas não processa `.aspx`/`.master`, não gera a aplicação Web Forms e não substitui o build no Visual Studio/MSBuild com .NET Framework 4.8.

### Playwright — dependências e descoberta

Em cópia temporária de `tests/e2e`, executei `npm ci` e `npx playwright test --list`:

```text
Version 1.65.2
Total: 15 tests in 1 file
```

A suíte foi ampliada para 15 casos. **Nenhum teste E2E foi executado**, pois não há aplicação Web Forms em execução nesta máquina.

### Verificações estáticas

- `.csproj` e `Web.config` analisados como XML; válidos. O `.sln` foi tratado como texto de solução, não como XML.
- Todos os `.cs` e conteúdos Web referenciados estão incluídos no `.csproj`.
- Caminhos locais `~/...` usados pelas páginas existem.
- `Session` permanece centralizada em `SessaoPortal`; domínio, aplicação e infraestrutura não referenciam `System.Web`.
- `Inherits`, namespaces, designers e `ContentPlaceHolder` foram conferidos por inspeção.
- Cinco nomes de integrantes conferidos no `LEIA-ME.md`.

## Testes bloqueados

| Verificação | Situação |
|---|---|
| Build MSBuild/.NET Framework 4.8 | Bloqueado: sem Windows/MSBuild/.NET Framework |
| Execução IIS Express | Bloqueado: sem IIS Express |
| Postbacks, ViewState, Session e 404 em execução | Bloqueado: depende da aplicação Web Forms |
| E2E Playwright (15 casos) | Bloqueado: depende da aplicação em execução |
| Teclado, console, requisições e responsividade reais | Bloqueado: depende de navegador contra a aplicação |
| Harness no alvo original `net9.0` | Bloqueado: sem targeting pack/runtime net9 nesta máquina |

## Evidências anteriores

As capturas e `evidencias/resultados.json` continuam sendo evidência da versão de 01/12/2026. Elas não foram editadas nem apresentadas como resultado da versão corrigida. As mudanças de situação acadêmica, bolsa, link de artigo, coorientador e mensagens exigem nova validação visual e funcional no Windows.

## Conclusão desta revisão

As correções de código e documentação foram aplicadas e o harness isolado passou com 122 verificações. A Parte 1 **não está integralmente validada**: o build/execução Web Forms e o E2E permanecem bloqueados por ambiente. Não há declaração de ausência absoluta de defeitos.
