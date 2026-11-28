[CmdletBinding()]
param(
    [ValidateSet('vendor', 'fix')][string]$Driver = 'fix',
    [int]$PulseMs = 300,
    [double]$SlewOffsetDeg = 1.0,
    [switch]$Park,
    [switch]$FindHome
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$exe = Join-Path $repo 'src\ASCOM.HUBOI.Telescope\bin\Release\ASCOM.HuboiFix.exe'
$clsid = [Guid]'71dded08-8d4f-47e4-b28a-37f6d5809be9'
$failures = New-Object System.Collections.Generic.List[string]

function Say([string]$text) { '{0}  {1}' -f (Get-Date -Format 'HH:mm:ss.fff'), $text }

function Wait-Until([scriptblock]$condition, [int]$timeoutMs) {
    $watch = [System.Diagnostics.Stopwatch]::StartNew()
    while ($watch.ElapsedMilliseconds -lt $timeoutMs) {
        if (& $condition) { return $watch.ElapsedMilliseconds }
        Start-Sleep -Milliseconds 50
    }
    return -1
}

function Get-Position($telescope) {
    'RA {0:N5} h, Dec {1:N4} deg, Alt {2:N3}, Az {3:N3}' -f $telescope.RightAscension, $telescope.Declination, $telescope.Altitude, $telescope.Azimuth
}

$server = $null
if ($Driver -eq 'fix') {
    if (Get-Process -Name 'ASCOM.HuboiFix' -ErrorAction SilentlyContinue) { throw 'ASCOM.HuboiFix is already running' }
    $server = Start-Process $exe -ArgumentList '-Embedding' -PassThru
    Start-Sleep -Seconds 2
    $telescope = [Activator]::CreateInstance([Type]::GetTypeFromCLSID($clsid))
}
else {
    $telescope = New-Object -ComObject 'ASCOM.HUBOI.Telescope'
}

try {
    $telescope.Connected = $true
    Start-Sleep -Milliseconds 1500
    Say ("connected: {0}" -f (Get-Position $telescope))
    Say ("AtPark {0}, AtHome {1}, Tracking {2}, SideOfPier {3}, guide rate {4:N6} deg/s, site {5:N4} / {6:N4}" -f $telescope.AtPark, $telescope.AtHome, $telescope.Tracking, $telescope.SideOfPier, $telescope.GuideRateRightAscension, $telescope.SiteLatitude, $telescope.SiteLongitude)
    $wasTracking = $telescope.Tracking

    if ($telescope.AtPark) {
        $telescope.Unpark()
        Say 'unparked'
    }

    $telescope.Tracking = $true
    $elapsed = Wait-Until { $telescope.Tracking } 3000
    if ($elapsed -lt 0) { $failures.Add('Tracking did not read true within 3 s') }
    Say ("Tracking = true, read back true after {0} ms" -f $elapsed)

    $before = Get-Position $telescope
    foreach ($direction in 0..3) {
        $watch = [System.Diagnostics.Stopwatch]::StartNew()
        $telescope.PulseGuide($direction, $PulseMs)
        $callMs = $watch.ElapsedMilliseconds
        $during = $telescope.IsPulseGuiding
        $elapsed = Wait-Until { -not $telescope.IsPulseGuiding } ($PulseMs + 2000)
        $total = $watch.ElapsedMilliseconds
        if (-not $during) { $failures.Add("pulse $direction`: IsPulseGuiding was false right after the call") }
        if ($elapsed -lt 0) { $failures.Add("pulse $direction`: IsPulseGuiding stayed true") }
        Say ("pulse dir {0} {1} ms: call returned in {2} ms, guiding flag {3}, cleared after {4} ms" -f $direction, $PulseMs, $callMs, $during, $total)
        Start-Sleep -Milliseconds 300
    }
    Say ("after pulses: {0} (was {1})" -f (Get-Position $telescope), $before)

    foreach ($axis in 0, 1) {
        $rates = @($telescope.AxisRates($axis))
        $minimum = ($rates | ForEach-Object { $_.Minimum } | Measure-Object -Minimum).Minimum
        $maximum = ($rates | ForEach-Object { $_.Maximum } | Measure-Object -Maximum).Maximum
        $rate = [Math]::Max($minimum, 0.25)
        $before = Get-Position $telescope
        $telescope.MoveAxis($axis, $rate)
        Start-Sleep -Milliseconds 1000
        $moving = $telescope.Slewing
        $telescope.MoveAxis($axis, 0)
        Start-Sleep -Milliseconds 1200
        $middle = Get-Position $telescope
        $stopped = -not $telescope.Slewing
        $telescope.MoveAxis($axis, -$rate)
        Start-Sleep -Milliseconds 1000
        $telescope.MoveAxis($axis, 0)
        Start-Sleep -Milliseconds 1200
        if (-not $moving) { $failures.Add("axis $axis`: Slewing false while moving") }
        if (-not $stopped) { $failures.Add("axis $axis`: Slewing true after stop") }
        if ($middle -eq $before) { $failures.Add("axis $axis`: position did not change") }
        Say ("axis {0}: rates {1:N4}..{2:N4} deg/s, moved at {3:N4}; before [{4}] after 1 s [{5}] back [{6}]" -f $axis, $minimum, $maximum, $rate, $before, $middle, (Get-Position $telescope))
    }

    $ra = $telescope.RightAscension
    $dec = $telescope.Declination
    $targetDec = $dec + $SlewOffsetDeg
    if ($targetDec -gt 85) { $targetDec = $dec - $SlewOffsetDeg }
    $watch = [System.Diagnostics.Stopwatch]::StartNew()
    $telescope.SlewToCoordinatesAsync($ra, $targetDec)
    $started = $telescope.Slewing
    $elapsed = Wait-Until { -not $telescope.Slewing } 60000
    Start-Sleep -Milliseconds 1500
    if (-not $started) { $failures.Add('slew: Slewing false right after SlewToCoordinatesAsync') }
    if ($elapsed -lt 0) { $failures.Add('slew: Slewing stayed true for 60 s') }
    $error1 = [Math]::Abs($telescope.Declination - $targetDec) * 3600
    if ($error1 -gt 120) { $failures.Add(("slew: ended {0:N0} arcsec from the target declination" -f $error1)) }
    Say ("slew to Dec {0:N4}: finished after {1} ms, now {2}, Dec error {3:N0} arcsec" -f $targetDec, $elapsed, (Get-Position $telescope), $error1)

    $telescope.SlewToCoordinatesAsync($telescope.RightAscension, $targetDec + 5)
    Start-Sleep -Milliseconds 700
    $telescope.AbortSlew()
    $elapsed = Wait-Until { -not $telescope.Slewing } 10000
    if ($elapsed -lt 0) { $failures.Add('abort: Slewing stayed true for 10 s after AbortSlew') }
    Say ("abort during a slew: Slewing false after {0} ms, now {1}" -f $elapsed, (Get-Position $telescope))

    $telescope.SlewToCoordinatesAsync($telescope.RightAscension, $dec)
    $elapsed = Wait-Until { -not $telescope.Slewing } 60000
    Start-Sleep -Milliseconds 1500
    if ($elapsed -lt 0) { $failures.Add('return slew: Slewing stayed true for 60 s') }
    Say ("slew back: finished after {0} ms, now {1}" -f $elapsed, (Get-Position $telescope))

    if ($Park) {
        $telescope.Park()
        $elapsed = Wait-Until { $telescope.AtPark } 90000
        if ($elapsed -lt 0) { $failures.Add('park: AtPark did not become true within 90 s') }
        Say ("park: AtPark true after {0} ms, now {1}" -f $elapsed, (Get-Position $telescope))
        $telescope.Unpark()
        Start-Sleep -Milliseconds 1500
        if ($telescope.AtPark) { $failures.Add('unpark: AtPark still true') }
        Say ("unpark: AtPark {0}, Tracking {1}" -f $telescope.AtPark, $telescope.Tracking)
    }

    if ($FindHome) {
        $watch = [System.Diagnostics.Stopwatch]::StartNew()
        $telescope.FindHome()
        Say ("FindHome returned after {0:N1} s, AtHome {1}, now {2}" -f $watch.Elapsed.TotalSeconds, $telescope.AtHome, (Get-Position $telescope))
        if (-not $telescope.AtHome) { $failures.Add('home: AtHome false after FindHome') }
    }

    $telescope.Tracking = $wasTracking
    Start-Sleep -Milliseconds 1500
    Say ("Tracking restored to {0}, reads {1}" -f $wasTracking, $telescope.Tracking)
}
catch {
    $failures.Add("exception: $($_.Exception.Message)")
    try { $telescope.AbortSlew() } catch { }
}
finally {
    try { $telescope.Connected = $false } catch { $failures.Add("disconnect: $($_.Exception.Message)") }
    [void][System.Runtime.InteropServices.Marshal]::FinalReleaseComObject($telescope)
    [GC]::Collect()
    [GC]::WaitForPendingFinalizers()
}

if ($server) {
    if ($server.WaitForExit(15000)) { Say 'server exited by itself' } else { $failures.Add('server still alive 15 s after release'); Stop-Process -Id $server.Id -Force }
}

''
if ($failures.Count -eq 0) { 'PASS' } else { "FAIL ($($failures.Count))"; $failures }
