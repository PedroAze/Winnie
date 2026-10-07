param([string]$Serial = '')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$adb = 'C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe'
$device = @(); if ($Serial) { $device = @('-s', $Serial) }
& $adb @device reverse tcp:5081 tcp:5081
if ($LASTEXITCODE -ne 0) { throw 'Conecte e autorize o celular.' }
$email = 'android-' + [guid]::NewGuid().ToString('N') + '@example.test'
$password = 'Teste!9a' + [guid]::NewGuid().ToString('N')
$body = @{email=$email;password=$password} | ConvertTo-Json
$null = Invoke-RestMethod 'https://localhost:5081/api/assistente/auth/register' -Method Post -ContentType application/json -Body $body
$message = $null
for ($i=0; $i -lt 20; $i++) {
    $list = Invoke-RestMethod http://127.0.0.1:8025/api/v1/messages
    $message = $list.messages | Where-Object { @($_.To | ForEach-Object { $_.Address }) -contains $email } | Select-Object -First 1
    if ($message) { break }; Start-Sleep -Milliseconds 500
}
if (-not $message) { throw 'Email de confirmacao nao recebido.' }
$text = (Invoke-RestMethod ('http://127.0.0.1:8025/api/v1/message/' + $message.ID)).Text
$link = [Net.WebUtility]::HtmlDecode([regex]::Match($text, 'https://\S+').Value)
$uri = [uri]$link
if ($uri.Host -ne 'localhost' -or $uri.Port -ne 5081 -or $uri.Scheme -ne 'https') { throw 'Origem de confirmacao inesperada.' }
$null = Invoke-WebRequest $link -UseBasicParsing
[xml]$manifest = Get-Content (Join-Path $root 'src/Finance.Android/obj/Debug/net10.0-android/android/AndroidManifest.xml')
$ns = 'http://schemas.android.com/apk/res/android'
$activity = $manifest.manifest.application.activity | Where-Object { $_.GetAttribute('label',$ns) -eq 'Meu perfil' }
if (-not $activity) { throw 'Compile o APK atual antes deste teste.' }
$result = & $adb @device shell am instrument --user 0 -w -e email $email -e senha $password -e perfilActivity $activity.GetAttribute('name',$ns) br.com.finance.assistente.tests/br.com.finance.assistente.tests.InstrumentacaoNativa
$result | Write-Output
if (($result -join "`n") -notmatch 'PASS:') { throw 'Teste no Android falhou.' }
Write-Host 'Login pela tela Android validado com pessoa ficticia; credenciais nao foram salvas no PC.'
