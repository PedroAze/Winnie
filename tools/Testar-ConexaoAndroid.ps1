param([string]$Serial = '')
$ErrorActionPreference = 'Stop'
& (Join-Path $PSScriptRoot 'Conectar-AndroidLocal.ps1') -Serial $Serial
Add-Type -AssemblyName System.Net.Http
$client = New-Object System.Net.Http.HttpClient
$client.Timeout = [TimeSpan]::FromSeconds(5)
try {
    try { $response = $client.GetAsync('https://localhost:5081/api/assistente/perfil').GetAwaiter().GetResult() }
    catch { throw 'API HTTPS5081 inacessivel. Recarregue o VS Code e inicie o Assistente. Confira se o terminal mostra https://localhost:5081.' }
    try {
        if ([int]$response.StatusCode -ne 401) { throw "Resposta inesperada: HTTP$([int]$response.StatusCode). Confira ModoAplicacao=Assistente." }
        Write-Host 'OK: API do Assistente responde em HTTPS5081 e ponte USB preparada. Agora tente entrar no celular.'
    } finally { $response.Dispose() }
} finally { $client.Dispose() }
