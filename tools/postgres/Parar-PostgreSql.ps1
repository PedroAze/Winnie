[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$diretorio = Split-Path -Parent $PSCommandPath
$configuracao = Join-Path $diretorio 'postgres.local.env'

if (-not (Test-Path -LiteralPath $configuracao))
{
    throw 'A configuração local ainda não existe.'
}

docker compose --env-file $configuracao -f (Join-Path $diretorio 'compose.yaml') down
