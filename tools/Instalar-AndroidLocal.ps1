param(
    [string]$Serial = ''
)

$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$projeto = Join-Path $raiz 'src/Finance.Android/Finance.Android.csproj'
$artefatos = Join-Path $raiz '.local/android-install'

$adbComando = Get-Command adb -ErrorAction SilentlyContinue
if ($null -eq $adbComando) {
    throw 'ADB não foi encontrado. Abra o Android SDK ou configure o platform-tools no PATH.'
}

if ([string]::IsNullOrWhiteSpace($Serial)) {
    $dispositivos = @(& $adbComando.Source devices |
        Select-String '\sdevice$' |
        ForEach-Object { ($_.Line -split '\s+')[0] })

    if ($dispositivos.Count -eq 0) {
        throw 'Nenhum Android pronto para instalação. Ative Depuração sem fio (ou conecte o USB), confirme a autorização e execute a tarefa novamente.'
    }

    if ($dispositivos.Count -gt 1) {
        throw 'Há mais de um Android conectado. Execute no terminal: .\tools\Instalar-AndroidLocal.ps1 -Serial <identificador>'
    }

    $Serial = $dispositivos[0]
}

Write-Host "Compilando e instalando no Android $Serial..."
& dotnet build $projeto -c Debug --artifacts-path $artefatos --verbosity minimal
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$apk = Get-ChildItem $artefatos -Recurse -Filter 'br.com.finance.assistente-Signed.apk' |
    Sort-Object LastWriteTimeUtc -Descending |
    Select-Object -First 1

if ($null -eq $apk) {
    throw 'O APK não foi gerado pela compilação.'
}

& $adbComando.Source -s $Serial install --no-streaming -r $apk.FullName
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

& $adbComando.Source -s $Serial shell monkey -p br.com.finance.assistente 1 | Out-Null
Write-Host 'Winnie atualizado e aberto no Android. Seus dados locais foram preservados.'




