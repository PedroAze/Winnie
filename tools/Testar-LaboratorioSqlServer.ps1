[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$artefatos = Join-Path $raiz '.local/laboratorio-sqlserver-validation'

if ([string]::IsNullOrWhiteSpace($env:FINANCE_TEST_SQLSERVER)) {
    Write-Error 'FINANCE_TEST_SQLSERVER não foi definido. Próximo passo: defina uma conexão local para o catálogo master antes de executar este roteiro.'
    exit 1
}

New-Item -ItemType Directory -Force -Path $artefatos | Out-Null
Write-Host 'Validando somente o laboratório histórico de Conta com SQL Server temporário.'
& dotnet restore (Join-Path $raiz 'Finance.Backend.slnf') --artifacts-path $artefatos
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
& dotnet test (Join-Path $raiz 'tests/Finance.Api.Tests/Finance.Api.Tests.csproj') --no-restore --artifacts-path $artefatos --filter 'FullyQualifiedName!~Finance.Api.Tests.Assistente' --logger 'console;verbosity=minimal'
exit $LASTEXITCODE
