[CmdletBinding()]
param(
    [string]$ProgId = 'ASCOM.HUBOI.Telescope',
    [string]$Clsid = '',
    [ValidateSet('nina', 'phd2')][string]$Profile = 'nina',
    [int]$Seconds = 60,
    [int]$IntervalMs = 2000,
    [int]$PulseMs = 0,
    [string]$OutFile = ''
)

$ErrorActionPreference = 'Stop'

$profiles = @{
    nina = @('AtPark', 'AtHome', 'Tracking', 'CanSetTracking', 'TrackingRate', 'DeclinationRate', 'RightAscensionRate', 'Altitude', 'Azimuth', 'Declination', 'RightAscension', 'SiderealTime', 'SideOfPier', 'Slewing', 'CanSetGuideRates', 'GuideRateRightAscension', 'GuideRateDeclination', 'CanPulseGuide', 'IsPulseGuiding', 'UTCDate')
    phd2 = @('Slewing', 'IsPulseGuiding', 'SiderealTime', 'SideOfPier', 'Tracking', 'RightAscension', 'Declination')
}
$properties = $profiles[$Profile]

if ($Clsid) {
    $telescope = [Activator]::CreateInstance([Type]::GetTypeFromCLSID([Guid]$Clsid))
}
else {
    $telescope = New-Object -ComObject $ProgId
}

$lines = New-Object System.Collections.Generic.List[string]
$timings = @{}
foreach ($name in $properties) { $timings[$name] = New-Object System.Collections.Generic.List[double] }
$errors = @{}
$lastValues = @{}
$pulseDirection = 0
$pulses = 0

$connectWatch = [System.Diagnostics.Stopwatch]::StartNew()
$telescope.Connected = $true
$connectWatch.Stop()
$lines.Add(('{0} profile={1} interval={2} ms, connect took {3:N0} ms' -f (Get-Date -Format 'HH:mm:ss'), $Profile, $IntervalMs, $connectWatch.Elapsed.TotalMilliseconds))

$deadline = [DateTime]::UtcNow.AddSeconds($Seconds)
$cycles = 0
try {
    while ([DateTime]::UtcNow -lt $deadline) {
        $cycleWatch = [System.Diagnostics.Stopwatch]::StartNew()
        foreach ($name in $properties) {
            $watch = [System.Diagnostics.Stopwatch]::StartNew()
            try {
                $lastValues[$name] = $telescope.$name
            }
            catch {
                if ($errors.ContainsKey($name)) { $errors[$name]++ } else { $errors[$name] = 1 }
            }
            $watch.Stop()
            $timings[$name].Add($watch.Elapsed.TotalMilliseconds)
        }
        if ($PulseMs -gt 0) {
            try {
                $telescope.PulseGuide($pulseDirection, $PulseMs)
                $pulses++
            }
            catch {
                if ($errors.ContainsKey('PulseGuide')) { $errors['PulseGuide']++ } else { $errors['PulseGuide'] = 1 }
            }
            $pulseDirection = ($pulseDirection + 1) % 4
        }
        $cycles++
        $cycleWatch.Stop()
        $rest = $IntervalMs - [int]$cycleWatch.Elapsed.TotalMilliseconds
        if ($rest -gt 0) { Start-Sleep -Milliseconds $rest }
    }
}
finally {
    $disconnectWatch = [System.Diagnostics.Stopwatch]::StartNew()
    try { $telescope.Connected = $false } catch { $lines.Add("disconnect failed: $($_.Exception.Message)") }
    $disconnectWatch.Stop()
    [void][System.Runtime.InteropServices.Marshal]::FinalReleaseComObject($telescope)
    $telescope = $null
    [GC]::Collect()
    [GC]::WaitForPendingFinalizers()
}

$lines.Add(('cycles: {0}, pulses: {1}, disconnect took {2:N0} ms' -f $cycles, $pulses, $disconnectWatch.Elapsed.TotalMilliseconds))
$lines.Add(('{0,-26} {1,6} {2,8} {3,8} {4,8} {5,7}  {6}' -f 'property', 'calls', 'median', 'p90', 'max', 'errors', 'last value'))
$total = 0.0
foreach ($name in $properties) {
    $values = $timings[$name].ToArray()
    [Array]::Sort($values)
    if ($values.Length -eq 0) { continue }
    $sum = 0.0
    foreach ($value in $values) { $sum += $value }
    $total += $sum
    $errorCount = 0
    if ($errors.ContainsKey($name)) { $errorCount = $errors[$name] }
    $lines.Add(('{0,-26} {1,6} {2,8:N1} {3,8:N1} {4,8:N1} {5,7}  {6}' -f $name, $values.Length, $values[[int]($values.Length * 0.5)], $values[[Math]::Min($values.Length - 1, [int]($values.Length * 0.9))], $values[$values.Length - 1], $errorCount, $lastValues[$name]))
}
$lines.Add(('time inside calls: {0:N0} ms of {1:N0} ms = {2:N1}%' -f $total, ($Seconds * 1000), ($total / ($Seconds * 1000) * 100)))
if ($errors.ContainsKey('PulseGuide')) { $lines.Add(('PulseGuide errors: {0}' -f $errors['PulseGuide'])) }

if ($OutFile) { [System.IO.File]::WriteAllLines($OutFile, $lines) }
$lines
