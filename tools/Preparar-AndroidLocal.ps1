param([string]$Serial = '')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$local = Join-Path $root '.local'
New-Item -ItemType Directory -Force $local | Out-Null
$cert = Get-ChildItem Cert:\CurrentUser\My | Where-Object { $_.Extensions.Oid.Value -contains '1.3.6.1.4.1.311.84.1.1' -and $_.NotAfter -gt (Get-Date) } | Sort-Object NotBefore -Descending | Select-Object -First 1
if (-not $cert) { throw 'Configure o certificado de desenvolvimento com dotnet dev-certs https --trust.' }
[IO.File]::WriteAllBytes((Join-Path $local 'https_local.cer'), $cert.Export([Security.Cryptography.X509Certificates.X509ContentType]::Cert))
'<network-security-config><base-config cleartextTrafficPermitted="false"><trust-anchors><certificates src="system" /></trust-anchors></base-config><domain-config><domain>localhost</domain><trust-anchors><certificates src="@raw/https_local" /></trust-anchors></domain-config></network-security-config>' | Set-Content (Join-Path $local 'network_security_config.xml') -Encoding UTF8
$adb = 'C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe'
$device = @(); if ($Serial) { $device = @('-s', $Serial) }
& $adb @device reverse tcp:5081 tcp:5081
if ($LASTEXITCODE -ne 0) { throw 'Conecte e autorize o Android.' }
Write-Host 'USB configurado. Certificado publico exportado para o APK Debug; nenhuma chave privada exportada.'
Write-Host 'Compile o aplicativo e inicie a API no perfil Assistente.'
