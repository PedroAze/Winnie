[CmdletBinding()]
param(
    [switch]$CriarConfiguracao
)

$ErrorActionPreference = 'Stop'
$diretorio = Split-Path -Parent $PSCommandPath
$configuracao = Join-Path $diretorio 'postgres.local.env'
$exemplo = Join-Path $diretorio 'postgres.local.env.example'

if (-not (Test-Path -LiteralPath $configuracao))
{
    if (-not $CriarConfiguracao)
    {
        throw "Crie o arquivo local com: .\Iniciar-PostgreSql.ps1 -CriarConfiguracao. Depois altere a senha em postgres.local.env e execute o script novamente."
    }

    Copy-Item -LiteralPath $exemplo -Destination $configuracao
    Write-Host "Arquivo postgres.local.env criado. Troque a senha local antes de iniciar o banco."
    return
}

docker compose --env-file $configuracao -f (Join-Path $diretorio 'compose.yaml') up -d
docker compose --env-file $configuracao -f (Join-Path $diretorio 'compose.yaml') ps
