# Valida o servidor real e SMTP local; cria uma pessoa ficticia nova por execucao.
# Executar com a API iniciada pelo perfil Assistente. Nao ignora validacao TLS.
$ErrorActionPreference = 'Stop'
$base = 'https://localhost:5081'
$email = 'validacao-' + [guid]::NewGuid().ToString('N') + '@example.test'
$password = 'Inicial!9a' + [guid]::NewGuid().ToString('N')
$newPassword = 'Alterada!8b' + [guid]::NewGuid().ToString('N')
Add-Type -AssemblyName System.Net.Http
$client = New-Object System.Net.Http.HttpClient
$client.Timeout = [TimeSpan]::FromSeconds(15)
function Request([string]$method, [string]$path, $body, [string]$token, [int]$expected) {
    $request = New-Object System.Net.Http.HttpRequestMessage -ArgumentList @((New-Object System.Net.Http.HttpMethod($method)), ($base + $path))
    try {
        if ($null -ne $body) { $request.Content = New-Object System.Net.Http.StringContent -ArgumentList @(($body | ConvertTo-Json -Compress), [Text.Encoding]::UTF8, 'application/json') }
        if ($token) { $request.Headers.Authorization = New-Object System.Net.Http.Headers.AuthenticationHeaderValue('Bearer', $token) }
        try {
            $response = $client.SendAsync($request).GetAwaiter().GetResult()
        } catch {
            $cause = $_.Exception
            while ($cause.InnerException) { $cause = $cause.InnerException }
            if ($cause -is [System.Net.Sockets.SocketException]) {
                throw 'API inacessivel em https://localhost:5081. Inicie o perfil Assistente (o laboratorio usa5080). No terminal: dotnet run --project src/Finance.Api --launch-profile Assistente. Depois execute este teste em outro terminal.'
            }
            throw ('Falha de transporte HTTPS em localhost:5081 (' + $cause.GetType().Name + '). Confira a API e a confianca do certificado com dotnet dev-certs https --check --trust. Nenhuma validacao TLS foi desativada.')
        }
        try {
            if ([int]$response.StatusCode -ne $expected) { throw "${method} ${path}: esperado $expected, recebido $([int]$response.StatusCode)." }
            $text = $response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
            if ($text -and $response.Content.Headers.ContentType.MediaType -eq 'application/json') { return ($text | ConvertFrom-Json) }
        } finally { $response.Dispose() }
    } finally { $request.Dispose() }
}
function EmailText([string]$subject) {
    for ($i = 0; $i -lt 20; $i++) {
        $list = Invoke-RestMethod 'http://127.0.0.1:8025/api/v1/messages'
        $mail = $list.messages | Where-Object { ($_.Subject -eq $subject) -and (@($_.To | ForEach-Object { $_.Address }) -contains $email) } | Select-Object -First 1
        if ($mail) { return (Invoke-RestMethod ('http://127.0.0.1:8025/api/v1/message/' + $mail.ID)).Text }
        Start-Sleep -Milliseconds 500
    }
    throw 'Email da validacao nao encontrado na caixa local.'
}
try {
    $null = Request GET '/api/assistente/perfil' $null '' 401
    $null = Request POST '/api/assistente/auth/register' @{email=$email;password=$password} '' 200
    Write-Host 'PASS cadastro e envio SMTP'
    $null = Request POST '/api/assistente/auth/login' @{email=$email;password=$password} '' 401
    Write-Host 'PASS login bloqueado antes da confirmacao'
    $message = EmailText 'Confirme seu acesso'
    $link = [Net.WebUtility]::HtmlDecode([regex]::Match($message, 'https://\S+').Value)
    $uri = [uri]$link
    if ($uri.Scheme -ne 'https' -or $uri.Host -ne 'localhost' -or $uri.Port -ne 5081) { throw 'Origem do link de confirmacao inesperada.' }
    $null = Request GET $uri.PathAndQuery $null '' 200
    Write-Host 'PASS confirmacao pelo link recebido'
    $tokens = Request POST '/api/assistente/auth/login' @{email=$email;password=$password} '' 200
    $null = Request PUT '/api/assistente/perfil' @{nomeExibicao='Pessoa de validacao local'} $tokens.accessToken 200
    $profile = Request GET '/api/assistente/perfil' $null $tokens.accessToken 200
    if ($profile.nomeExibicao -ne 'Pessoa de validacao local') { throw 'Perfil nao foi preservado.' }
    Write-Host 'PASS login e persistencia do perfil'
    $null = Request POST '/api/assistente/auth/forgotPassword' @{email=$email} '' 200
    $reset = EmailText 'Recuperacao de acesso'
    $code = ($reset -replace '^Codigo de recuperacao:\s*', '').Trim()
    $null = Request POST '/api/assistente/auth/resetPassword' @{email=$email;resetCode=$code;newPassword=$newPassword} '' 200
    $null = Request GET '/api/assistente/perfil' $null $tokens.accessToken 401
    $null = Request POST '/api/assistente/auth/refresh' @{refreshToken=$tokens.refreshToken} '' 401
    $null = Request POST '/api/assistente/auth/login' @{email=$email;password=$password} '' 401
    $newTokens = Request POST '/api/assistente/auth/login' @{email=$email;password=$newPassword} '' 200
    Write-Host 'PASS recuperacao, senha anterior rejeitada e sessao anterior revogada'
    $null = Request POST '/api/assistente/auth/logout' $null $newTokens.accessToken 204
    $null = Request GET '/api/assistente/perfil' $null $newTokens.accessToken 401
    $null = Request POST '/api/assistente/auth/refresh' @{refreshToken=$newTokens.refreshToken} '' 401
    Write-Host 'PASS logout revoga acesso e refresh'
    Write-Host "Jornada aprovada. Pessoa ficticia mantida no banco: $email"
    Write-Host 'Emails visiveis em http://127.0.0.1:8025. Senhas e tokens nao foram gravados.'
} finally { $client.Dispose() }
