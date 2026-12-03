<#
.SYNOPSIS
    Prepara bancos novos e exclusivos da Parte 2 do Portal GPFA.

.DESCRIPTION
    Verifica sqlcmd e a conexão, recusa bancos já existentes, executa os
    scripts na ordem correta e registra tudo em log. Não instala ferramentas,
    não usa senhas no código e não remove bancos parcialmente criados.

    Bancos:
      Demo          -> 00, 01, 02, 03, 04
      TesteSchema   -> 00, 01, 01-schema-tests.sql (schema vazio)
      TesteFluxos   -> 00, 01, 02, 03, 02-fluxos-manutencao.sql, 03-fluxos-projetos.sql
      TesteCSharp   -> 00, 01, 02, 03 (seed para os testes de integração)

.PARAMETER Servidor
    Instância SQL Server ou LocalDB, por exemplo (localdb)\MSSQLLocalDB.

.PARAMETER BancoDemo
    Nome do banco de demonstração. Deve corresponder ao Web.config.

.PARAMETER BancoTesteSchema
    Nome do banco vazio para 01-schema-tests.sql.

.PARAMETER BancoTesteFluxos
    Nome do banco com seed para os testes SQL de fluxo.

.PARAMETER BancoTesteCSharp
    Nome do banco com seed para os testes C#. Deve corresponder ao App.config.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File .\scripts\Preparar-Bancos.ps1 `
      -Servidor "(localdb)\MSSQLLocalDB" `
      -BancoDemo "GPFA_Portal_Parte2_Demo" `
      -BancoTesteSchema "GPFA_Portal_Parte2_Test_B2A" `
      -BancoTesteFluxos "GPFA_Portal_Parte2_Test_B5" `
      -BancoTesteCSharp "GPFA_Portal_Parte2_Test_B6"
#>

[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$Servidor,

    [Parameter(Mandatory = $true)]
    [string]$BancoDemo,

    [Parameter(Mandatory = $true)]
    [string]$BancoTesteSchema,

    [Parameter(Mandatory = $true)]
    [string]$BancoTesteFluxos,

    [Parameter(Mandatory = $true)]
    [string]$BancoTesteCSharp
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$raiz = Split-Path -Parent $PSScriptRoot
$sqlDir = Join-Path $raiz 'database'
$testDir = Join-Path $raiz 'tests\sql'
$logDir = Join-Path $raiz 'logs'
$log = Join-Path $logDir ('preparar-bancos-' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '.log')

function Write-Log {
    param([string]$Mensagem)

    $linha = '[{0}] {1}' -f (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'), $Mensagem
    Write-Host $linha
    Add-Content -Path $log -Value $linha -Encoding UTF8
}

function Assert-NomeBanco {
    param(
        [string]$Nome,
        [string]$Parametro,
        [switch]$ExigeTeste
    )

    if ([string]::IsNullOrWhiteSpace($Nome)) {
        throw "O parâmetro $Parametro é obrigatório."
    }

    if ($Nome -notmatch '^GPFA_Portal_Parte2_[A-Za-z0-9_]+$') {
        throw "O valor de $Parametro deve seguir o padrão GPFA_Portal_Parte2_<sufixo>, usando apenas letras, números e sublinhado."
    }

    if ($ExigeTeste -and $Nome -notmatch '^GPFA_Portal_Parte2_Test') {
        throw "O valor de $Parametro deve começar com GPFA_Portal_Parte2_Test."
    }
}

function Get-CatalogoConfig {
    param(
        [string]$Caminho,
        [string]$NomeConexao
    )

    if (-not (Test-Path -LiteralPath $Caminho)) {
        throw "Arquivo de configuração não encontrado: $Caminho"
    }

    [xml]$xml = Get-Content -LiteralPath $Caminho -Raw
    $conexoes = @($xml.configuration.connectionStrings.add)
    $conexao = $conexoes | Where-Object { $_.name -eq $NomeConexao } | Select-Object -First 1

    if ($null -eq $conexao) {
        throw "A conexão '$NomeConexao' não foi encontrada em $Caminho."
    }

    Add-Type -AssemblyName System.Data | Out-Null
    $builder = New-Object -TypeName System.Data.SqlClient.SqlConnectionStringBuilder -ArgumentList $conexao.connectionString
    return [pscustomobject]@{
        Catalogo = $builder.InitialCatalog
        Servidor = $builder.DataSource
    }
}

function Invoke-SqlFile {
    param(
        [string]$Banco,
        [string]$Arquivo,
        [string]$Descricao
    )

    $caminho = Join-Path $sqlDir $Arquivo
    if ($Descricao -like 'teste*') {
        $caminho = Join-Path $testDir $Arquivo
    }

    if (-not (Test-Path -LiteralPath $caminho)) {
        throw "Script não encontrado: $caminho"
    }

    Write-Log "==> $Descricao | banco=$Banco | script=$Arquivo"
    $argumentos = @(
        '-S', $Servidor,
        '-E',
        '-b',
        '-f', '65001',
        '-r', '1',
        '-d', 'master',
        '-v', "DbName=$Banco",
        '-i', $caminho
    )

    $saida = & $script:sqlcmd @argumentos 2>&1
    $codigo = $LASTEXITCODE

    foreach ($linha in @($saida)) {
        Write-Log ("    " + [string]$linha)
    }

    if ($codigo -ne 0) {
        throw "Falha ao executar $Arquivo no banco $Banco (código $codigo). O banco não será apagado automaticamente."
    }
}

try {
    New-Item -ItemType Directory -Force -Path $logDir | Out-Null
    Write-Log 'Preparacao de bancos da Parte 2 iniciada.'
    Write-Log "Servidor informado: $Servidor"
    Write-Log "Log: $log"

    Assert-NomeBanco -Nome $BancoDemo -Parametro '-BancoDemo'
    if ($BancoDemo -match '^GPFA_Portal_Parte2_Test') {
        throw 'O banco de demonstração não pode ser um banco de teste (prefixo GPFA_Portal_Parte2_Test).'
    }
    Assert-NomeBanco -Nome $BancoTesteSchema -Parametro '-BancoTesteSchema' -ExigeTeste
    Assert-NomeBanco -Nome $BancoTesteFluxos -Parametro '-BancoTesteFluxos' -ExigeTeste
    Assert-NomeBanco -Nome $BancoTesteCSharp -Parametro '-BancoTesteCSharp' -ExigeTeste

    $nomes = @($BancoDemo, $BancoTesteSchema, $BancoTesteFluxos, $BancoTesteCSharp)
    if (($nomes | Select-Object -Unique).Count -ne $nomes.Count) {
        throw 'Os quatro nomes de banco devem ser distintos.'
    }

    $comandoSqlcmd = Get-Command sqlcmd -ErrorAction SilentlyContinue
    if ($null -eq $comandoSqlcmd) {
        throw 'sqlcmd não foi encontrado no PATH. Instale/ajuste o ambiente do SQL Server antes de executar.'
    }
    $script:sqlcmd = $comandoSqlcmd.Source

    if ($Servidor -match '\(localdb\)') {
        $comandoLocalDb = Get-Command sqllocaldb -ErrorAction SilentlyContinue
        if ($null -eq $comandoLocalDb) {
            Write-Log 'AVISO: sqllocaldb não encontrado; a conexão será testada diretamente pelo sqlcmd.'
        }
        else {
            $saidaLocalDb = & $comandoLocalDb.Source info 2>&1
            foreach ($linha in @($saidaLocalDb)) {
                Write-Log ("[sqllocaldb] " + [string]$linha)
            }
        }
    }

    Write-Log 'Testando conexão com a instância...'
    $saidaConexao = & $script:sqlcmd -S $Servidor -E -b -h -1 -W -Q 'SET NOCOUNT ON; SELECT @@SERVERNAME;' 2>&1
    $codigoConexao = $LASTEXITCODE
    foreach ($linha in @($saidaConexao)) {
        Write-Log ("    " + [string]$linha)
    }
    if ($codigoConexao -ne 0) {
        throw 'Não foi possível conectar à instância informada com autenticação integrada.'
    }

    Write-Log 'Conferindo se os bancos já existem...'
    foreach ($nome in $nomes) {
        $saidaDb = & $script:sqlcmd -S $Servidor -E -b -h -1 -W -Q "SET NOCOUNT ON; SELECT CASE WHEN DB_ID(N'$nome') IS NULL THEN 0 ELSE 1 END;" 2>&1
        $codigoDb = $LASTEXITCODE
        $valor = (($saidaDb | Out-String).Trim())
        if ($codigoDb -ne 0) {
            throw "Não foi possível conferir a existência do banco $nome."
        }
        if ($valor -ne '0') {
            throw "O banco $nome já existe. Nenhum banco será criado, recriado ou limpo."
        }
    }

    $configWeb = Get-CatalogoConfig -Caminho (Join-Path $raiz 'PortalGpfa.Web\Web.config') -NomeConexao 'PortalGpfa'
    $configTestes = Get-CatalogoConfig -Caminho (Join-Path $raiz 'tests\GPFA.IntegrationTests\App.config') -NomeConexao 'PortalGpfa'
    if ($configWeb.Catalogo -ne $BancoDemo) {
        throw "Web.config aponta para o banco '$($configWeb.Catalogo)', mas -BancoDemo é '$BancoDemo'. Ajuste o Web.config ou use o nome configurado; nada foi alterado."
    }
    if ($configWeb.Servidor -ne $Servidor) {
        throw "Web.config aponta para o servidor '$($configWeb.Servidor)', mas -Servidor é '$Servidor'. Ajuste o Web.config ou use a mesma instância; nada foi alterado."
    }
    if ($configTestes.Catalogo -ne $BancoTesteCSharp) {
        throw "App.config aponta para o banco '$($configTestes.Catalogo)', mas -BancoTesteCSharp é '$BancoTesteCSharp'. Ajuste o App.config ou use o nome configurado; nada foi alterado."
    }
    if ($configTestes.Servidor -ne $Servidor) {
        throw "App.config aponta para o servidor '$($configTestes.Servidor)', mas -Servidor é '$Servidor'. Ajuste o App.config ou use a mesma instância; nada foi alterado."
    }

    Write-Log 'Preparando banco de demonstração...'
    Invoke-SqlFile -Banco $BancoDemo -Arquivo '00-create-database.sql' -Descricao 'criação'
    Invoke-SqlFile -Banco $BancoDemo -Arquivo '01-schema.sql' -Descricao 'schema'
    Invoke-SqlFile -Banco $BancoDemo -Arquivo '02-views.sql' -Descricao 'views'
    Invoke-SqlFile -Banco $BancoDemo -Arquivo '03-seed.sql' -Descricao 'seed'
    Invoke-SqlFile -Banco $BancoDemo -Arquivo '04-verificar-integridade.sql' -Descricao 'integridade'

    Write-Log 'Preparando banco de teste de schema (vazio)...'
    Invoke-SqlFile -Banco $BancoTesteSchema -Arquivo '00-create-database.sql' -Descricao 'criação'
    Invoke-SqlFile -Banco $BancoTesteSchema -Arquivo '01-schema.sql' -Descricao 'schema'
    Invoke-SqlFile -Banco $BancoTesteSchema -Arquivo '01-schema-tests.sql' -Descricao 'teste schema'

    Write-Log 'Preparando banco de testes SQL de fluxo (com seed)...'
    Invoke-SqlFile -Banco $BancoTesteFluxos -Arquivo '00-create-database.sql' -Descricao 'criação'
    Invoke-SqlFile -Banco $BancoTesteFluxos -Arquivo '01-schema.sql' -Descricao 'schema'
    Invoke-SqlFile -Banco $BancoTesteFluxos -Arquivo '02-views.sql' -Descricao 'views'
    Invoke-SqlFile -Banco $BancoTesteFluxos -Arquivo '03-seed.sql' -Descricao 'seed'
    Invoke-SqlFile -Banco $BancoTesteFluxos -Arquivo '02-fluxos-manutencao.sql' -Descricao 'teste fluxos manutenção'
    Invoke-SqlFile -Banco $BancoTesteFluxos -Arquivo '03-fluxos-projetos.sql' -Descricao 'teste fluxos projetos'

    Write-Log 'Preparando banco dos testes C# (com seed)...'
    Invoke-SqlFile -Banco $BancoTesteCSharp -Arquivo '00-create-database.sql' -Descricao 'criação'
    Invoke-SqlFile -Banco $BancoTesteCSharp -Arquivo '01-schema.sql' -Descricao 'schema'
    Invoke-SqlFile -Banco $BancoTesteCSharp -Arquivo '02-views.sql' -Descricao 'views'
    Invoke-SqlFile -Banco $BancoTesteCSharp -Arquivo '03-seed.sql' -Descricao 'seed'

    Write-Log 'Preparacao concluida com sucesso.'
    Write-Log "Demo: $BancoDemo"
    Write-Log "Teste SQL schema: $BancoTesteSchema"
    Write-Log "Teste SQL fluxos: $BancoTesteFluxos"
    Write-Log "Teste C#: $BancoTesteCSharp"
    exit 0
}
catch {
    Write-Log ('ERRO: ' + $_.Exception.Message)
    Write-Error $_
    exit 1
}
