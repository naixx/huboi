[CmdletBinding()]
param(
    [int]$Reconnects = 30,
    [int]$Lifecycles = 6,
    [int]$Abandons = 3,
    [string]$BusyPort = 'COM12',
    [int]$ExitTimeoutSeconds = 15
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$exe = Join-Path $repo 'src\ASCOM.HUBOI.Telescope\bin\Release\ASCOM.HuboiFix.exe'
$clsid = [Guid]'71dded08-8d4f-47e4-b28a-37f6d5809be9'
$processName = 'ASCOM.HuboiFix'
$failures = New-Object System.Collections.Generic.List[string]

function Start-Server {
    if (Get-Process -Name $processName -ErrorAction SilentlyContinue) { throw "$processName is already running" }
    $process = Start-Process $exe -ArgumentList '-Embedding' -PassThru
    Start-Sleep -Seconds 2
    $process
}

function New-Telescope {
    [Activator]::CreateInstance([Type]::GetTypeFromCLSID($clsid))
}

function Remove-Telescope($telescope) {
    [void][System.Runtime.InteropServices.Marshal]::FinalReleaseComObject($telescope)
    [GC]::Collect()
    [GC]::WaitForPendingFinalizers()
}

function Wait-ServerExit($process, [string]$what) {
    $watch = [System.Diagnostics.Stopwatch]::StartNew()
    if ($process.WaitForExit($ExitTimeoutSeconds * 1000)) {
        return $watch.Elapsed.TotalSeconds
    }
    $failures.Add("$what`: server still alive after $ExitTimeoutSeconds s")
    Stop-Process -Id $process.Id -Force
    Start-Sleep -Seconds 1
    return -1
}

"reconnects in one server process: $Reconnects"
$server = Start-Server
$telescope = New-Telescope
$connectTimes = New-Object System.Collections.Generic.List[double]
$disconnectTimes = New-Object System.Collections.Generic.List[double]
for ($i = 1; $i -le $Reconnects; $i++) {
    try {
        $watch = [System.Diagnostics.Stopwatch]::StartNew()
        $telescope.Connected = $true
        $connectTimes.Add($watch.Elapsed.TotalMilliseconds)
        $ra = $telescope.RightAscension
        $pier = $telescope.SideOfPier
        $tracking = $telescope.Tracking
        $watch.Restart()
        $telescope.Connected = $false
        $disconnectTimes.Add($watch.Elapsed.TotalMilliseconds)
    }
    catch {
        $failures.Add("reconnect $i`: $($_.Exception.Message)")
    }
}
if ($connectTimes.Count -gt 0) {
    '  connect ms: median {0:N0}, max {1:N0}; disconnect ms: median {2:N0}, max {3:N0}' -f ($connectTimes | Sort-Object)[[int]($connectTimes.Count / 2)], ($connectTimes | Measure-Object -Maximum).Maximum, ($disconnectTimes | Sort-Object)[[int]($disconnectTimes.Count / 2)], ($disconnectTimes | Measure-Object -Maximum).Maximum
}
Remove-Telescope $telescope
'  server exit after release: {0:N1} s' -f (Wait-ServerExit $server 'reconnect run')

"full lifecycles: $Lifecycles"
for ($i = 1; $i -le $Lifecycles; $i++) {
    $server = Start-Server
    try {
        $telescope = New-Telescope
        $telescope.Connected = $true
        Start-Sleep -Milliseconds (200 * $i)
        $ra = $telescope.RightAscension
        $telescope.Connected = $false
        Remove-Telescope $telescope
    }
    catch {
        $failures.Add("lifecycle $i`: $($_.Exception.Message)")
    }
    '  {0}: exit {1:N1} s' -f $i, (Wait-ServerExit $server "lifecycle $i")
}

"release without disconnect: $Abandons"
for ($i = 1; $i -le $Abandons; $i++) {
    $server = Start-Server
    try {
        $telescope = New-Telescope
        $telescope.Connected = $true
        Start-Sleep -Milliseconds 700
        Remove-Telescope $telescope
    }
    catch {
        $failures.Add("abandon $i`: $($_.Exception.Message)")
    }
    '  {0}: exit {1:N1} s' -f $i, (Wait-ServerExit $server "abandon $i")
}

"port busy ($BusyPort held by this script)"
$blocker = New-Object System.IO.Ports.SerialPort($BusyPort, 115200)
for ($attempt = 1; ; $attempt++) {
    try {
        $blocker.Open()
        break
    }
    catch {
        if ($attempt -ge 25) { throw }
        Start-Sleep -Milliseconds 200
    }
}
try {
    $server = Start-Server
    $telescope = New-Telescope
    $refused = $false
    $watch = [System.Diagnostics.Stopwatch]::StartNew()
    try {
        $telescope.Connected = $true
    }
    catch {
        $refused = $true
        '  Connected = true failed after {0:N0} ms: {1}' -f $watch.Elapsed.TotalMilliseconds, $_.Exception.Message
    }
    if (-not $refused) { $failures.Add('busy port: Connected = true did not fail') }
    if ($telescope.Connected) { $failures.Add('busy port: Connected reads true') }
    Remove-Telescope $telescope
    '  exit {0:N1} s' -f (Wait-ServerExit $server 'busy port')
}
finally {
    $blocker.Close()
}

''
if ($failures.Count -eq 0) {
    'PASS'
}
else {
    "FAIL ($($failures.Count))"
    $failures
}
