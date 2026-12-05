[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$diretorio = Split-Path -Parent $PSCommandPath
$configuracao = Join-Path $diretorio 'postgres.local.env'

if (-not (Test-Path -LiteralPath $configuracao))
{
    throw 'Crie primeiro a configuracao com .\Iniciar-PostgreSql.ps1 -CriarConfiguracao.'
}

$valores = @{}
foreach ($linha in Get-Content -LiteralPath $configuracao)
{
    if ($linha -match '^\s*([A-Z_]+)=(.+)\s*$') { $valores[$matches[1]] = $matches[2].Trim() }
}

foreach ($nome in 'POSTGRES_DB', 'POSTGRES_USER', 'POSTGRES_PASSWORD')
{
    if ([string]::IsNullOrWhiteSpace($valores[$nome])) { throw "A chave $nome nao foi encontrada em postgres.local.env." }
}

$env:ConnectionStrings__Assistente = "Host=localhost;Port=5432;Database=$($valores['POSTGRES_DB']);Username=$($valores['POSTGRES_USER']);Password=$($valores['POSTGRES_PASSWORD']);Include Error Detail=false"
$env:Assistente__Banco__Provedor = 'PostgreSql'

dotnet ef database update --project src/Finance.Infrastructure/Finance.Infrastructure.csproj --startup-project src/Finance.Api/Finance.Api.csproj --context AssistentePostgreSqlDbContext
