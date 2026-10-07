param([switch]$Abrir)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$local = Join-Path $root '.local/mailpit'
$exe = Join-Path $local 'mailpit.exe'
New-Item -ItemType Directory -Force $local | Out-Null
if (-not (Test-Path $exe)) {
    $zip = Join-Path $local 'mailpit.zip'
    Invoke-WebRequest 'https://github.com/axllent/mailpit/releases/download/v1.31.4/mailpit-windows-amd64.zip' -OutFile $zip -UseBasicParsing
    $expected = '0dd6ec909a6f5b2b66682b22d82abce97ab793e30766bf2f642b691e70a4a16b'
    if ((Get-FileHash $zip -Algorithm SHA256).Hash -ne $expected) { throw 'Checksum do Mailpit invalido.' }
    Expand-Archive -LiteralPath $zip -DestinationPath $local -Force
}
$existing = @(Get-Process mailpit -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe })
if ($existing.Count -eq 0) {
    $busy = @(Get-NetTCPConnection -State Listen -ErrorAction SilentlyContinue | Where-Object LocalPort -In 1025,8025)
    if ($busy.Count -gt 0) { throw 'Portas 1025/8025 ocupadas. Verifique o processo antes de iniciar outra caixa.' }
    Start-Process -FilePath $exe -ArgumentList '--listen 127.0.0.1:8025 --smtp 127.0.0.1:1025 --database mailpit.db' -WorkingDirectory $local -WindowStyle Hidden -RedirectStandardOutput (Join-Path $local 'stdout.log') -RedirectStandardError (Join-Path $local 'stderr.log') | Out-Null
}
$ready = $false
for ($i = 0; $i -lt 20; $i++) {
    try { $null = Invoke-RestMethod 'http://127.0.0.1:8025/api/v1/info'; $ready = $true; break } catch { Start-Sleep -Milliseconds 250 }
}
if (-not $ready) { throw 'Mailpit nao iniciou. Confira .local/mailpit/stderr.log.' }
Write-Host 'Caixa de email local: http://127.0.0.1:8025'
if ($Abrir) { Start-Process 'http://127.0.0.1:8025' }
