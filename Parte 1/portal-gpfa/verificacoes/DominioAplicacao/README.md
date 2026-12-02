# Verificação isolada de domínio e aplicação

Harness de linha de comando para executar as regras de domínio e as consultas da camada de aplicação em uma cópia de trabalho.

## Escopo

- Compila os arquivos reais de `PortalGpfa.Web/Dominio`, `Infraestrutura/CargaPortalFicticio.cs` e `Aplicacao/ConsultasPortal.cs`.
- Usa `LangVersion` 7.3 e o alvo declarado `net9.0`, **fora** do alvo do produto.
- Não compila Web Forms, não usa `System.Web` e não substitui a validação no Windows.
- Não faz parte da solução `PortalGpfa.sln` e não altera o alvo .NET Framework 4.8 do produto.

## Requisito do alvo

O projeto de verificação declara `net9.0`; é necessário um SDK/runtime com esse targeting pack. Não fixe uma versão de SDK sem conferir o ambiente. Em uma cópia temporária sem .NET 9, é possível alterar somente a cópia para o runtime disponível e registrar que o alvo original não foi testado.

## Como executar

Na raiz do repositório:

```bash
dotnet run --project verificacoes/DominioAplicacao/PortalGpfa.Verificacoes.DominioAplicacao.csproj
```

Resultado esperado na revisão de 02/12/2026:

```text
OK: 122 verificações de domínio e aplicação concluídas.
```

## Situação de P06

A decisão de grupo de 02/12/2026 introduziu `SituacaoEstudante` (`Ativo`/`Concluido`) e `BolsistaIniciacaoCientifica`. Estudante ativo exige exatamente uma orientação atual de pesquisador cadastrado; concluído pode manter somente orientação passada. Felipe permanece como concluído com histórico passado. A decisão não é um esclarecimento do professor.
