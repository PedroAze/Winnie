param([string]$Serial = '')
$ErrorActionPreference = 'Stop'
$adb = 'C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe'
if (-not (Test-Path $adb)) { throw 'ADB nao encontrado no Android SDK local.' }
$arguments = @(); if ($Serial) { $arguments = @('-s', $Serial) }
& $adb @arguments reverse tcp:5081 tcp:5081
if ($LASTEXITCODE -ne 0) { throw 'Conecte o Android e autorize a depuracao USB. Com varios aparelhos, use -Serial SERIAL.' }
Write-Host 'Conexao USB preparada: celular localhost:5081 -> API do PC localhost:5081.'
