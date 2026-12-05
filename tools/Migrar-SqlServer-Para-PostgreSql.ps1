param(
    [switch]$Aplicar,
    [switch]$BackupConfirmado
)

$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$api = Join-Path $raiz 'src/Finance.Api/Finance.Api.csproj'
$envPostgres = Join-Path $raiz 'tools/postgres/postgres.local.env'
$migrador = Join-Path $raiz 'tools/Finance.PostgreSqlMigrator/Finance.PostgreSqlMigrator.csproj'

if (-not (Test-Path -LiteralPath $envPostgres)) { throw 'Crie e inicie o PostgreSQL local antes da cópia.' }

# A leitura não imprime a connection string; ela só é entregue ao processo filho.
$segredo = & dotnet user-secrets list --project $api 2>$null |
    Where-Object { $_ -like 'ConnectionStrings:AssistenteSqlServer = *' } | Select-Object -First 1
if ([string]::IsNullOrWhiteSpace($segredo)) {
    $segredo = & dotnet user-secrets list --project $api 2>$null |
        Where-Object { $_ -like 'ConnectionStrings:Assistente = *' } | Select-Object -First 1
}
if ([string]::IsNullOrWhiteSpace($segredo)) { throw 'Não encontrei ConnectionStrings:Assistente nos User Secrets da API.' }
$origem = $segredo.Substring('ConnectionStrings:Assistente = '.Length)

$valores = @{}
Get-Content -LiteralPath $envPostgres | ForEach-Object {
    if ($_ -match '^([^#=]+)=(.*)$') { $valores[$matches[1]] = $matches[2] }
}
foreach ($chave in 'POSTGRES_DB', 'POSTGRES_USER', 'POSTGRES_PASSWORD') {
    if ([string]::IsNullOrWhiteSpace($valores[$chave])) { throw "Configuração PostgreSQL inválida: $chave." }
}

$env:FINANCE_MIGRACAO_SQLSERVER = $origem
$env:FINANCE_MIGRACAO_POSTGRES = "Host=localhost;Port=5432;Database=$($valores.POSTGRES_DB);Username=$($valores.POSTGRES_USER);Password=$($valores.POSTGRES_PASSWORD);Include Error Detail=false"
try {
    $argumentos = @()
    if ($Aplicar) { $argumentos += '--aplicar' }
    if ($BackupConfirmado) { $argumentos += '--backup-confirmado' }
    & dotnet run --project $migrador -- @argumentos
}
finally {
    Remove-Item Env:FINANCE_MIGRACAO_SQLSERVER -ErrorAction SilentlyContinue
    Remove-Item Env:FINANCE_MIGRACAO_POSTGRES -ErrorAction SilentlyContinue
}
