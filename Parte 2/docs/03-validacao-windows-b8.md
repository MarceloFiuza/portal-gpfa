# Validação da Parte 2 no Windows — roteiro único (B8)

> **Guia único de validação da Parte 2.** Este documento prepara a execução real no Windows. Ele **não** declara a aplicação concluída e **não** substitui os resultados que ainda precisam ser obtidos.
>
> **Estado em 05/12/2026 (revisão final):** roteiro e script de preparação conferidos; a verba por pesquisador e os testes correspondentes continuam implementados em código. A revisão corrigiu a configuração transacional da aplicação, o tratamento de identificadores inválidos em formulários, o link de correção dos destaques e inconsistências documentais. A compilação C# isolada contra referências 4.8.1 foi repetida com sucesso. Nenhum banco foi criado, nenhum script SQL foi executado, o Web Forms não foi compilado no Visual Studio/IIS Express e nenhum teste SQL ou C# foi executado neste ambiente Linux; esses resultados continuam pendentes no Windows.

Todos os comandos partem da pasta `Parte 2`:

```powershell
Set-Location "C:\caminho\do\repositorio\portal-gpfa\Parte 2"
```

Os caminhos abaixo são relativos a essa pasta. Se não usar LocalDB, troque a instância nos comandos e também o `Data Source` de `Web.config` e `App.config`; o script recusa servidor divergente.

## 0. Bancos, regras e escopo

Serão usados **quatro bancos novos e distintos**:

| Uso | Nome previsto | Preparação | Configuração |
|---|---|---|---|
| Demonstração da aplicação | `GPFA_Portal_Parte2_Demo` | `00`, `01`, `02`, `03`, `04` | `PortalGpfa.Web/Web.config` |
| Testes SQL de schema | `GPFA_Portal_Parte2_Test_B2A` | `00`, `01`, `01-schema-tests.sql` | Nenhuma |
| Testes SQL de fluxo | `GPFA_Portal_Parte2_Test_B5` | `00`, `01`, `02`, `03`, `02-fluxos-manutencao.sql`, `03-fluxos-projetos.sql` | Nenhuma |
| Testes de integração C# | `GPFA_Portal_Parte2_Test_B6` | `00`, `01`, `02`, `03` | `tests/GPFA.IntegrationTests/App.config` |

São necessários **dois bancos SQL de teste**, e não apenas um: `01-schema-tests.sql` exige schema vazio, enquanto `02-fluxos-manutencao.sql` e `03-fluxos-projetos.sql` exigem o seed. O banco de demonstração e o banco dos testes C# também são exclusivos entre si.

Regras desta validação:

- Não execute os scripts em banco existente, de produção ou de outra aplicação.
- Não use o banco de demonstração para testes automatizados.
- Não apague, recrie, limpe ou faça `DROP` em banco parcialmente criado.
- Não use senhas ou credenciais nos arquivos; a configuração usa autenticação integrada.
- Não instale ferramentas automaticamente nesta rodada.
- Use dados temporários identificáveis, por exemplo com o prefixo `TESTE B8`, e não remova os dados do seed para testar exclusões.
- A área de manutenção não tem autenticação; execute-a apenas em ambiente local de demonstração.

## A. Pré-requisitos da aplicação

Ambiente mínimo:

- Windows 10 ou 11.
- Visual Studio 2022 com a carga de trabalho **Desenvolvimento Web e ASP.NET**.
- .NET Framework 4.8 Developer Pack/Targeting Pack.
- SQL Server Express LocalDB (`MSSQLLocalDB`) ou uma instância SQL Server local autorizada.
- `sqlcmd` disponível no `PATH`.
- IIS Express, instalado com o Visual Studio.
- PowerShell 5.1 ou superior.

Confira a pasta, a solução, o `sqlcmd` e a conexão antes de prosseguir:

```powershell
Test-Path .\PortalGpfa.sln
Test-Path .\PortalGpfa.Web\Web.config
Get-Command sqlcmd -ErrorAction Stop

sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -Q "SELECT @@VERSION;"
```

Se usar LocalDB, a instância pode ser conferida com:

```powershell
sqllocaldb info MSSQLLocalDB
```

Se a instância escolhida for outra, substitua `(localdb)\MSSQLLocalDB` em todos os comandos. Se o comando de conexão falhar, pare e corrija o ambiente; não inicie a preparação dos bancos.

## B. Pré-requisitos dos testes automatizados

Além dos itens acima, os testes exigem:

- MSBuild do Visual Studio 2022, disponível no **Developer Command Prompt/PowerShell for VS 2022**. O projeto Web é Web Forms e não deve ser compilado apenas com `dotnet build`.
- SDK do .NET disponível para `dotnet test`; o Visual Studio normalmente o instala.
- Acesso ao NuGet ou cache local para restaurar os pacotes do projeto de testes.
- O projeto de testes usa `Microsoft.NET.Test.Sdk` **17.11.1**, `MSTest.TestAdapter` **3.6.4** e `MSTest.TestFramework` **3.6.4**.

Confira as ferramentas e os arquivos:

```powershell
msbuild -version
dotnet --info
Test-Path .\tests\GPFA.IntegrationTests\GPFA.IntegrationTests.csproj
Test-Path .\tests\GPFA.IntegrationTests\App.config
```

O `App.config` dos testes deve apontar somente para `GPFA_Portal_Parte2_Test_B6`. O próprio código dos testes recusa uma conexão cujo catálogo não comece com `GPFA_Portal_Parte2_Test`, impedindo o uso acidental do banco de demonstração.

## C. Preparação dos bancos

O script `scripts/Preparar-Bancos.ps1` faz o pré-voo, recusa bancos existentes, cria somente bancos novos, executa os scripts na ordem correta, para no primeiro erro e grava a saída em log.

Execute:

```powershell
New-Item -ItemType Directory -Force .\logs | Out-Null

powershell -ExecutionPolicy Bypass -File .\scripts\Preparar-Bancos.ps1 `
  -Servidor "(localdb)\MSSQLLocalDB" `
  -BancoDemo "GPFA_Portal_Parte2_Demo" `
  -BancoTesteSchema "GPFA_Portal_Parte2_Test_B2A" `
  -BancoTesteFluxos "GPFA_Portal_Parte2_Test_B5" `
  -BancoTesteCSharp "GPFA_Portal_Parte2_Test_B6"
```

O script:

1. exige os quatro nomes e recusa nomes repetidos;
2. verifica se `sqlcmd` existe e testa a conexão com a instância;
3. confere se algum dos quatro bancos já existe e interrompe antes de criar qualquer um;
4. confere se `Web.config` aponta para o servidor escolhido e para `GPFA_Portal_Parte2_Demo`;
5. confere se `App.config` aponta para o servidor escolhido e para `GPFA_Portal_Parte2_Test_B6`;
6. executa, nesta ordem:
   - demonstração: `00`, `01`, `02`, `03`, `04`;
   - teste de schema vazio: `00`, `01`, `01-schema-tests.sql`;
   - teste de fluxos com seed: `00`, `01`, `02`, `03`, `02-fluxos-manutencao.sql`, `03-fluxos-projetos.sql`;
   - teste C# com seed: `00`, `01`, `02`, `03`;
7. grava a saída em `.\logs\preparar-bancos-<data-hora>.log` e retorna código de saída diferente de zero na primeira falha.

O `04-verificar-integridade.sql` é somente leitura e informativo: ele não altera dados e não transforma uma linha de problema em erro de `sqlcmd`. Depois da preparação, confira no log as consultas 1 a 10 e 14; elas devem retornar zero linhas. As consultas 11 a 13 são informativas; a 13 lista possíveis repetições de financiamento, que a regra atual permite.

O script não instala ferramentas, não usa usuário/senha, não executa `DROP` e não apaga um banco parcialmente criado. Se houver falha, leia o log e o banco criado parcialmente deve ser preservado para análise; para uma nova tentativa, use nomes novos e ajuste as configurações manualmente.

Antes de executar, uma conferência somente leitura também pode ser feita manualmente:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -Q @"
SELECT name
FROM sys.databases
WHERE name IN
(
    N'GPFA_Portal_Parte2_Demo',
    N'GPFA_Portal_Parte2_Test_B2A',
    N'GPFA_Portal_Parte2_Test_B5',
    N'GPFA_Portal_Parte2_Test_B6'
);
"@
```

O resultado esperado é **nenhuma linha**. Se algum nome aparecer, não execute o script e não reutilize esse banco.

Se for necessário executar os scripts sem o PowerShell, use o mesmo `DbName` em todos os passos e confira o destino antes de cada execução. Exemplo do banco de demonstração:

```powershell
$db = "GPFA_Portal_Parte2_Demo"

sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -d master -v DbName="$db" -i ".\database\00-create-database.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -d master -v DbName="$db" -i ".\database\01-schema.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -d master -v DbName="$db" -i ".\database\02-views.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -d master -v DbName="$db" -i ".\database\03-seed.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -d master -v DbName="$db" -i ".\database\04-verificar-integridade.sql"
```

O script é a forma recomendada porque centraliza a ordem, o log e as recusas de segurança. A execução manual acima é uma alternativa ao script, não um complemento: não a execute nos bancos que o script já criou. Para os testes SQL, os arquivos estão em `tests/sql/` e só aceitam nomes que começam com `GPFA_Portal_Parte2_Test`.

### C.1. Configuração e reinício

- `PortalGpfa.Web/Web.config` deve apontar para a mesma instância escolhida e para `GPFA_Portal_Parte2_Demo`.
- `tests/GPFA.IntegrationTests/App.config` deve apontar para a mesma instância escolhida e para `GPFA_Portal_Parte2_Test_B6`.
- O script confere servidor e banco nos dois arquivos e interrompe se houver divergência; ele não altera configurações silenciosamente.
- Se você trocar a conexão manualmente, pare e reinicie o IIS Express antes de abrir as páginas Web Forms.
- O `App.config` é copiado para `bin\Debug\net48\GPFA.IntegrationTests.dll.config` durante o build. Se alterar o `App.config`, recompile o projeto de testes antes de executar `dotnet test --no-build`; a cópia antiga em `bin` não é atualizada sozinha.

## D. Compilação

Abra o **Developer PowerShell for VS 2022** na pasta `Parte 2`.

Restaure as dependências e compile a solução com MSBuild:

```powershell
New-Item -ItemType Directory -Force .\logs | Out-Null

msbuild .\PortalGpfa.sln /t:Restore /p:Configuration=Debug /p:Platform="Any CPU" /m 2>&1 |
  Tee-Object -FilePath .\logs\msbuild-restore-b8.log

msbuild .\PortalGpfa.sln /t:Build /p:Configuration=Debug /p:Platform="Any CPU" /m /v:minimal 2>&1 |
  Tee-Object -FilePath .\logs\msbuild-build-b8.log
```

Confira `${LASTEXITCODE}` após cada comando; o resultado esperado é `0`. O build deve compilar `PortalGpfa.Web` para `bin\` e `GPFA.IntegrationTests` para `bin\Debug\net48`. Não use `dotnet build` como substituto do build Web Forms. Se o alvo `Restore` não estiver disponível no seu MSBuild, use a restauração de pacotes do Visual Studio 2022 antes do build.

O alvo declarado é **.NET Framework 4.8** com **C# 7.3**. A compilação C# isolada feita fora do Visual Studio usou referências 4.8.1 e é apenas parcial; ela não substitui este build da solução nem a execução das páginas. A revisão final recompilou o projeto Web e o projeto de testes isoladamente, sem executar SQL ou Web Forms.

## E. Execução dos testes

### E.1. Testes SQL

Os testes SQL já são executados pelo script da seção C nos bancos de teste. Confirme no log:

- `01-schema-tests.sql` termina com `Todos os casos de teste do schema foram aprovados.`;
- `02-fluxos-manutencao.sql` termina com `Todos os casos de fluxo da manutenção foram aprovados.`;
- `03-fluxos-projetos.sql` termina com `Todos os casos de fluxo de projetos foram aprovados.`;
- o script retornou código `0`.

Os três scripts fazem `ROLLBACK` dos dados de teste e interrompem com erro se houver qualquer caso diferente de `OK`. O banco de schema não recebe views nem seed; o banco de fluxos recebe views e seed.

Para repetir um teste SQL já preparado, sem criar banco, use os comandos abaixo (eles não devem ser executados no banco de demonstração):

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -v DbName="GPFA_Portal_Parte2_Test_B2A" -i ".\tests\sql\01-schema-tests.sql"

sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -v DbName="GPFA_Portal_Parte2_Test_B5" -i ".\tests\sql\02-fluxos-manutencao.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -v DbName="GPFA_Portal_Parte2_Test_B5" -i ".\tests\sql\03-fluxos-projetos.sql"
```

### E.2. Testes de integração C#

Depois do build, execute pelo runner configurado no projeto (Microsoft.NET.Test.Sdk + MSTest). A forma mais simples é:

```powershell
dotnet test .\tests\GPFA.IntegrationTests\GPFA.IntegrationTests.csproj `
  --no-build `
  --logger "trx;LogFileName=resultados-b8.trx" 2>&1 |
  Tee-Object -FilePath .\logs\testes-csharp-b8.log
```

O resultado esperado é **0 testes falharam**. Confira também `.\tests\GPFA.IntegrationTests\TestResults\` ou o diretório de resultados indicado pelo runner.

Se o ambiente tiver o VSTest Console e não tiver `dotnet`, a alternativa é executar o assembly gerado pelo build:

```powershell
vstest.console.exe .\tests\GPFA.IntegrationTests\bin\Debug\net48\GPFA.IntegrationTests.dll /Logger:trx
```

Se nenhum dos runners estiver no `PATH`, use o **Test Explorer** do Visual Studio 2022 no projeto `GPFA.IntegrationTests` após o build. O mecanismo configurado no projeto é o Microsoft.NET.Test.Sdk com o adaptador MSTest; não troque o projeto para outro framework de testes nesta validação.

Não execute os testes C# contra `GPFA_Portal_Parte2_Demo`. O `App.config` e a guarda de nome do banco devem apontar somente para `GPFA_Portal_Parte2_Test_B6`.

## F. Execução no IIS Express

Confira se o executável está disponível e inicie o site a partir da pasta `Parte 2`:

```powershell
$iis = (Get-Command iisexpress.exe -ErrorAction SilentlyContinue).Source
if (-not $iis) {
    foreach ($candidato in @(
        "C:\Program Files\IIS Express\iisexpress.exe",
        "C:\Program Files (x86)\IIS Express\iisexpress.exe"
    )) {
        if (Test-Path $candidato) {
            $iis = $candidato
            break
        }
    }
}
if (-not $iis -or -not (Test-Path $iis)) {
    throw "iisexpress.exe não encontrado. Abra a solução no Visual Studio e use F5, ou localize o IIS Express."
}

$site = Join-Path $PWD "PortalGpfa.Web"
& $iis "/path:$site" "/port:54321" "/systray:false"
```

Também é possível abrir `PortalGpfa.sln` no Visual Studio, confirmar `PortalGpfa.Web` como projeto de inicialização e usar **F5**; nesse caso a porta pode ser diferente da `54321`.

Abra, no mínimo:

- `http://localhost:54321/Default.aspx`
- `http://localhost:54321/Membros.aspx`
- `http://localhost:54321/Projetos.aspx`
- `http://localhost:54321/PerfilMembro.aspx?id=1` até `id=7`
- `http://localhost:54321/ProjetoDetalhe.aspx?id=101`, `102` e `103`
- `http://localhost:54321/Manutencao/Default.aspx`
- `http://localhost:54321/Manutencao/Relatorios.aspx`

Após alterar `Web.config`, pare o IIS Express e inicie novamente. Uma sessão antiga no navegador não deve ser usada como prova de persistência; feche-a e abra uma nova.

## G. Verificação manual mínima

Use dados temporários com prefixo `TESTE B8`. Não apague os registros do seed para criar cenários de exclusão. A coluna de resultado deve ser preenchida somente durante a execução real.

| # | Passo | Resultado esperado | Resultado |
|---|---|---|---|
| 1 | Abrir as páginas públicas e os sete perfis (`PerfilMembro.aspx?id=1` a `7`) e os projetos `101`, `102` e `103`. | Todas as páginas carregam sem erro técnico; os dados vêm do banco; os sete perfis do seed são exibidos conforme o tipo. | [ ] Aprovado [ ] Falhou |
| 2 | Conferir cinco destaques e relações acadêmicas em cada perfil. | Cada perfil publicado tem cinco destaques; pesquisadores mostram projetos/coordenação/participação; estudantes mostram projeto e orientação; técnico não recebe vínculo obrigatório. | [ ] Aprovado [ ] Falhou |
| 3 | Testar filtros de projetos e IDs inválidos/inexistentes. | O filtro por situação funciona; ID inválido ou não publicado retorna “não encontrado” ou aviso, sem stack trace; membro em preparação não é exposto no relatório. | [ ] Aprovado [ ] Falhou |
| 4 | Em `Manutencao/Membros.aspx`, criar um pesquisador ou técnico com nome `TESTE B8 ...`. | O novo membro fica em preparação (`Publicado = 0`), aparece na manutenção e não aparece nas páginas públicas. Um perfil sem cinco destaques não pode ser publicado. | [ ] Aprovado [ ] Falhou |
| 5 | Criar publicações para o membro temporário, abrir `Manutencao/Destaques.aspx`, testar quatro e seis destaques, salvar cinco e publicar. | Quatro e seis são bloqueados com mensagem; cinco são gravados; a publicação do perfil é permitida e o perfil passa a aparecer publicamente. | [ ] Aprovado [ ] Falhou |
| 6 | Criar um estudante `TESTE B8 ...` com um projeto e um orientador publicado. | O estudante ativo fica com um projeto e uma orientação principal atual; o perfil e os vínculos aparecem corretamente. | [ ] Aprovado [ ] Falhou |
| 7 | Trocar o orientador desse estudante e depois concluí-lo. | A orientação anterior vira histórica, a nova fica atual; após concluir, não resta orientação atual e o histórico é preservado. | [ ] Aprovado [ ] Falhou |
| 8 | Criar e editar um projeto `TESTE B8 ...` com coordenador, participantes e estudantes. | Coordenador e participantes são pesquisadores publicados; o coordenador não aparece duplicado como participante; o detalhe público reflete a equipe. | [ ] Aprovado [ ] Falhou |
| 9 | No formulário do estudante ou do projeto, tentar remover o último projeto do estudante. | A operação é bloqueada com mensagem e não deixa alteração parcial; o vínculo e a orientação permanecem coerentes. | [ ] Aprovado [ ] Falhou |
| 10 | No projeto temporário, cadastrar dois financiamentos com centavos (por exemplo `1234,56` e `10,00`), editar um e excluir outro. | Valores positivos com até duas casas são aceitos; edição e exclusão funcionam; o total do projeto e a página pública não duplicam valores; sem financiamento aparece “Sem financiamento informado”. | [ ] Aprovado [ ] Falhou |
| 11 | Abrir `Manutencao/Relatorios.aspx` e conferir projetos sem financiamento, total por projeto, total filtrado e total geral. | O projeto sem financiamento aparece; totais são calculados no banco, em pt-BR e com duas casas; o total geral permanece ao filtrar e o total filtrado muda sem duplicar equipe. | [ ] Aprovado [ ] Falhou |
| 12 | Conferir a seção “Verba captada em projetos sob sua coordenação” com os valores do seed e com o pesquisador em preparação criado no passo 4. | Ana R$ 120.000,00, Bruno R$ 85.000,00, Carla com um projeto concluído e “Sem financiamento informado”, total dos pesquisadores R$ 205.000,00. O pesquisador em preparação aparece identificado e com zero projetos. Participação de Bruno no projeto de Ana não altera a verba dele. | [ ] Aprovado [ ] Falhou |
| 13 | Aplicar o filtro de situação e conferir a mesma regra nos dois relatórios. | O filtro é aplicado tanto ao financiamento por projeto quanto à verba por pesquisador; o total dos pesquisadores é igual ao total filtrado dos projetos e o total geral permanece separado. | [ ] Aprovado [ ] Falhou |
| 14 | Conferir o relatório de destaques para membro publicado, link do perfil, links dos artigos e acesso direto com `membroId` em preparação. | O membro publicado mostra exatamente cinco destaques e links válidos; o membro em preparação não é exposto; perfil publicado inconsistente mostra aviso explícito e link de correção. | [ ] Aprovado [ ] Falhou |
| 15 | Testar exclusões permitidas e bloqueadas com dados temporários: crie um técnico temporário sem vínculos e tente excluir também um pesquisador/projeto temporários com vínculos. Não use os registros do seed como cobaias. | Técnico temporário sem vínculos pode ser excluído; pesquisador com projeto/orientação, publicação destacada e projeto com participantes/estudantes/financiamentos são bloqueados com mensagem; nenhum dado do seed é apagado. | [ ] Aprovado [ ] Falhou |
| 16 | Fechar o navegador, parar e reiniciar o IIS Express, e abrir novamente as páginas. | Os dados temporários e do seed continuam no banco; a aplicação não depende de `Session` para persistir os cadastros; a nova sessão lê os dados atuais. | [ ] Aprovado [ ] Falhou |
| 17 | Em ambiente local descartável, parar o SQL Server/LocalDB, abrir uma página e depois reiniciar o serviço. | A página exibe mensagem amigável de indisponibilidade, sem detalhes técnicos; após reiniciar o serviço, a aplicação volta a carregar. Não apague o banco. | [ ] Aprovado [ ] Falhou |
| 18 | Navegar por teclado e conferir o layout em tela pequena (por exemplo 390 × 844 no DevTools). | Foco visível, tabulação alcança navegação e formulários, ações funcionam por teclado; não há rolagem horizontal quebrada e os formulários continuam utilizáveis. | [ ] Aprovado [ ] Falhou |

Registre evidências no próprio ambiente: captura das telas, arquivo de log, `.trx` dos testes e observações na coluna de resultado. Não invente resultados para os itens que não foram executados.

## H. Decisão financeira e critérios para encerrar o B8

**Verba por pesquisador:** implementada conforme decisão do grupo, não do professor. A regra é a soma dos financiamentos dos projetos em que o pesquisador é o coordenador atualmente cadastrado, incluindo projetos em andamento e concluídos; participação sem coordenação não atribui verba; não há rateio, histórico ou valores fixos. Uma transferência de coordenação transfere o total do projeto. A tela e os testes usam essa decisão.

O B8 somente pode ser considerado concluído quando:

1. os quatro bancos forem criados em ambiente Windows e os logs de preparação retornarem sucesso;
2. o build da solução for aprovado com o alvo .NET Framework 4.8;
3. os três testes SQL retornarem sucesso;
4. os testes C# retornarem zero falhas, incluindo os casos de verba por coordenador;
5. a verificação manual da seção G estiver preenchida e aprovada, com evidências;
6. a versão publicada permanecer identificada como “revisão final — validação Windows pendente” até a execução real.

A versão publicada é uma **revisão final de código**, mas não declara a aplicação validada em execução nem produz uma comprovação de funcionamento integral. Aguarde o resultado da validação no Windows.
