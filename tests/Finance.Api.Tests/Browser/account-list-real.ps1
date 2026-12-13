$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
Set-Location $repo
$ownedDatabase = 'FinanceTests_' + [Guid]::NewGuid().ToString('N')
$apiProcess = $null
$databaseCreated = $false
$previousConnection = $env:ConnectionStrings__Finance
$previousEnvironment = $env:ASPNETCORE_ENVIRONMENT
$previousMode = $env:ModoAplicacao
try {
    & sqlcmd -S '.\SQLEXPRESS' -E -C -b -Q "CREATE DATABASE [$ownedDatabase]"
    if ($LASTEXITCODE -ne 0) { throw 'Could not create the test database' }
    $databaseCreated = $true
    $env:ConnectionStrings__Finance = "Server=.\SQLEXPRESS;Database=$ownedDatabase;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $env:ModoAplicacao = 'Laboratorio'
    & dotnet ef database update --project src/Finance.Infrastructure --startup-project src/Finance.Api --context FinanceDbContext --configuration Release --no-build
    if ($LASTEXITCODE -ne 0) { throw 'The test migration failed' }
    $listener = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback,0)
    $listener.Start()
    $testPort = $listener.LocalEndpoint.Port
    $listener.Stop()
    $testUrl = "http://127.0.0.1:$testPort"
    $apiProcess = Start-Process dotnet -ArgumentList @('run','--project','src/Finance.Api','-c','Release','--no-build','--no-launch-profile','--urls',$testUrl) -WorkingDirectory $repo -WindowStyle Hidden -PassThru -RedirectStandardOutput "$repo/TestResults/account-list-host.log" -RedirectStandardError "$repo/TestResults/account-list-host-error.log"
    $ready = $false
    for ($i=0;$i -lt 30;$i++) {
        try { $r=Invoke-WebRequest $testUrl -UseBasicParsing; if ($r.StatusCode -eq 200) {$ready=$true;break} } catch {}
        Start-Sleep -Milliseconds 500
    }
    if (!$ready) { throw 'The test API did not start' }
    & python tests/Finance.Api.Tests/Browser/account-list.py --url $testUrl
    if ($LASTEXITCODE -ne 0) { throw 'The visual journey failed' }
} finally {
    if ($apiProcess -and !$apiProcess.HasExited) {
        $children = Get-CimInstance Win32_Process -Filter "ParentProcessId = $($apiProcess.Id)"
        foreach($child in $children) {
            if ($child.ExecutablePath -and $child.ExecutablePath.StartsWith("$repo\src\Finance.Api\", [StringComparison]::OrdinalIgnoreCase)) {
                Stop-Process -Id $child.ProcessId -ErrorAction SilentlyContinue
            }
        }
        Stop-Process -Id $apiProcess.Id -ErrorAction SilentlyContinue
    }
    if ($databaseCreated -and $ownedDatabase -match '^FinanceTests_[0-9a-f]{32}$') {
        & sqlcmd -S '.\SQLEXPRESS' -E -C -b -Q "ALTER DATABASE [$ownedDatabase] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$ownedDatabase]"
    }
    $env:ConnectionStrings__Finance = $previousConnection
    $env:ASPNETCORE_ENVIRONMENT = $previousEnvironment
    $env:ModoAplicacao = $previousMode
}
