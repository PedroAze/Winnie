[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$arquivoAmbiente = Join-Path $PSScriptRoot 'postgres/postgres.local.env'
$compose = Join-Path $PSScriptRoot 'postgres/compose.yaml'
$artefatos = Join-Path $raiz '.local/assistente-validation'

function Falhar-PreRequisito([string]$mensagem, [string]$acao) {
    Write-Error "$mensagem`nPróximo passo: $acao"
    exit 1
}

if (-not (Test-Path $arquivoAmbiente)) {
    Falhar-PreRequisito 'A configuração local do PostgreSQL não foi encontrada.' '.\tools\postgres\Iniciar-PostgreSql.ps1 -CriarConfiguracao'
}

try { $null = & docker version --format '{{.Server.Version}}' 2>$null } catch {
    Falhar-PreRequisito 'Docker Desktop não está disponível.' 'Abra o Docker Desktop e espere o status Engine running.'
}

$containerId = (& docker compose --env-file $arquivoAmbiente -f $compose ps -q postgres 2>$null).Trim()
if ([string]::IsNullOrWhiteSpace($containerId)) {
    Falhar-PreRequisito 'O PostgreSQL local não está em execução.' '.\tools\postgres\Iniciar-PostgreSql.ps1'
}

$health = (& docker inspect -f '{{if .State.Health}}{{.State.Health.Status}}{{else}}{{.State.Status}}{{end}}' $containerId 2>$null).Trim()
if ($health -ne 'healthy') {
    Falhar-PreRequisito 'O PostgreSQL local ainda não está saudável.' 'Aguarde alguns segundos e execute .\tools\postgres\Iniciar-PostgreSql.ps1 novamente.'
}

$configuracao = @{}
Get-Content $arquivoAmbiente | ForEach-Object {
    $linha = $_.Trim()
    if ($linha -and -not $linha.StartsWith('#')) {
        $partes = $linha.Split('=', 2)
        if ($partes.Count -eq 2) { $configuracao[$partes[0].Trim()] = $partes[1].Trim() }
    }
}
foreach ($chave in 'POSTGRES_USER', 'POSTGRES_PASSWORD') {
    if ([string]::IsNullOrWhiteSpace($configuracao[$chave])) {
        Falhar-PreRequisito 'A configuração local do PostgreSQL está incompleta.' "Preencha $chave em tools\postgres\postgres.local.env."
    }
}

$env:FINANCE_TEST_POSTGRES = "Host=localhost;Port=5432;Database=postgres;Username=$($configuracao['POSTGRES_USER']);Password=$($configuracao['POSTGRES_PASSWORD']);Pooling=false"
New-Item -ItemType Directory -Force -Path $artefatos | Out-Null

Write-Host 'Validando o assistente com PostgreSQL temporário. Nenhum dado pessoal será usado.'
& dotnet restore (Join-Path $raiz 'Finance.Backend.slnf') --artifacts-path $artefatos
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

& dotnet test (Join-Path $raiz 'tests/Finance.Domain.Tests/Finance.Domain.Tests.csproj') --no-restore --artifacts-path $artefatos --logger 'console;verbosity=minimal'
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
& dotnet test (Join-Path $raiz 'tests/Finance.Mobile.Core.Tests/Finance.Mobile.Core.Tests.csproj') --no-restore --artifacts-path $artefatos --logger 'console;verbosity=minimal'
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
& dotnet test (Join-Path $raiz 'tests/Finance.Api.Tests/Finance.Api.Tests.csproj') --no-restore --artifacts-path $artefatos --filter 'FullyQualifiedName~Finance.Api.Tests.Assistant|FullyQualifiedName~Finance.Api.Tests.Pluggy' --logger 'console;verbosity=minimal'
exit $LASTEXITCODE
