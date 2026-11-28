[CmdletBinding()]
param(
    [ValidateSet('vendor', 'fix', 'installed')][string]$Driver = 'vendor',
    [string]$Label = 'scenario',
    [int]$Seconds = 60,
    [string[]]$Clients = @('nina', 'phd2'),
    [int]$NinaIntervalMs = 2000,
    [int]$Phd2IntervalMs = 1500,
    [int]$PulseMs = 0
)

$ErrorActionPreference = 'Stop'
$Clients = @($Clients | ForEach-Object { $_ -split ',' } | Where-Object { $_ })
$repo = Split-Path $PSScriptRoot -Parent
$outDir = Join-Path $repo ("measurements\{0}_{1}" -f (Get-Date -Format 'yyyyMMdd-HHmmss'), $Label)
New-Item -ItemType Directory -Force $outDir | Out-Null

$fixExe = Join-Path $repo 'src\ASCOM.HUBOI.Telescope\bin\Release\ASCOM.HuboiFix.exe'
$fixClsid = '71dded08-8d4f-47e4-b28a-37f6d5809be9'

if ($Driver -eq 'vendor') {
    $processName = 'ASCOM.HUBOI'
    $logFilter = 'ASCOM.Hubo-i.*'
    $target = @('-ProgId', 'ASCOM.HUBOI.Telescope')
}
elseif ($Driver -eq 'installed') {
    $processName = 'ASCOM.HuboiFix'
    $logFilter = 'ASCOM.HuboiFix.*'
    $target = @('-ProgId', 'ASCOM.HuboiFix.Telescope')
}
else {
    $processName = 'ASCOM.HuboiFix'
    $logFilter = 'ASCOM.HuboiFix.*'
    $target = @('-Clsid', $fixClsid)
}

$stale = Get-Process -Name $processName -ErrorAction SilentlyContinue
if ($stale) { throw "$processName is already running (pid $($stale.Id -join ', ')); stop it first" }

if ($Driver -eq 'fix') {
    Start-Process $fixExe -ArgumentList '-Embedding' | Out-Null
    Start-Sleep -Seconds 3
}

$clientScript = Join-Path $PSScriptRoot 'poll-client.ps1'
$clientProcesses = @()
foreach ($client in $Clients) {
    $interval = $NinaIntervalMs
    $pulse = 0
    if ($client -eq 'phd2') {
        $interval = $Phd2IntervalMs
        $pulse = $PulseMs
    }
    $outFile = Join-Path $outDir "client-$client.txt"
    $arguments = @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "`"$clientScript`"") + $target + @('-Profile', $client, '-Seconds', $Seconds, '-IntervalMs', $interval, '-PulseMs', $pulse, '-OutFile', "`"$outFile`"")
    $clientProcesses += Start-Process powershell -ArgumentList $arguments -PassThru -WindowStyle Hidden
    Start-Sleep -Milliseconds 700
}

Start-Sleep -Seconds 6
$sample = [Math]::Max(5, $Seconds - 14)
& (Join-Path $repo 'tools\measure-cpu.ps1') -Label $Label -Seconds $sample -DriverProcess $processName -LogFilter $logFilter -OtherProcesses @() -OutDir $outDir | Out-Null

$deadline = [DateTime]::UtcNow.AddSeconds(40)
foreach ($process in $clientProcesses) {
    $remaining = [int]($deadline - [DateTime]::UtcNow).TotalMilliseconds
    if ($remaining -lt 1) { $remaining = 1 }
    [void]$process.WaitForExit($remaining)
}
$hungClients = @($clientProcesses | Where-Object { -not $_.HasExited })

Start-Sleep -Seconds 5
$leftover = Get-Process -Name $processName -ErrorAction SilentlyContinue

''
"=== $Label ($Driver), output in $outDir"
foreach ($file in (Get-ChildItem $outDir -Filter 'client-*.txt')) {
    ''
    "--- $($file.Name)"
    Get-Content $file.FullName
}
foreach ($file in (Get-ChildItem $outDir -Filter 'huboi-cpu_*.txt')) {
    ''
    "--- $($file.Name)"
    Get-Content $file.FullName
}
''
"clients still running after the deadline: $($hungClients.Count)"
if ($leftover) {
    "driver process still alive 5 s after the clients finished: pid $($leftover.Id -join ', ')"
}
else {
    'driver process exited by itself'
}
