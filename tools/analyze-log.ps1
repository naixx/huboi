[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$Path,
    [long]$StartOffset = 0,
    [int]$BurstGapMs = 600,
    [int]$Top = 25
)

$ErrorActionPreference = 'Stop'

$blocking = @(
    'SiteLongitude Get',
    'SiteLatitude Get',
    'SideOfPier Get',
    'Tracking',
    'GuideRateRightAscension G',
    'GuideRateDeclination Get'
)

function Get-Percentile([double[]]$Sorted, [double]$Fraction) {
    if ($Sorted.Length -eq 0) { return 0 }
    $Sorted[[Math]::Min($Sorted.Length - 1, [int]($Sorted.Length * $Fraction))]
}

$lines = New-Object System.Collections.Generic.List[string]
$stream = New-Object System.IO.FileStream($Path, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read, [System.IO.FileShare]::ReadWrite)
try {
    [void]$stream.Seek($StartOffset, [System.IO.SeekOrigin]::Begin)
    $reader = New-Object System.IO.StreamReader($stream)
    while (-not $reader.EndOfStream) { $lines.Add($reader.ReadLine()) }
}
finally {
    $stream.Dispose()
}

$stamp = [regex]'^(\d\d):(\d\d):(\d\d)\.(\d\d\d) '
$firstMs = -1.0
$lastMs = -1.0
$previousCallMs = -1.0
$previousCallId = ''
$parsed = 0
$recvLines = 0
$exceptions = @{}
$durations = @{}
$failed = @{ 'SiteLongitude 0' = 0; 'SiteLatitude 0' = 0; 'SideOfPier Unknown' = 0; 'GuideRate 0' = 0 }

foreach ($line in $lines) {
    if ($line.Length -lt 39) { continue }
    $match = $stamp.Match($line)
    if (-not $match.Success) { continue }
    $ms = ([int]$match.Groups[1].Value * 3600 + [int]$match.Groups[2].Value * 60 + [int]$match.Groups[3].Value) * 1000.0 + [int]$match.Groups[4].Value
    if ($firstMs -lt 0) { $firstMs = $ms }
    $lastMs = $ms
    $parsed++

    $id = $line.Substring(13, 25).Trim()
    $message = $line.Substring(39)

    if ($id -eq 'frmMain') {
        if ($message.StartsWith('recv - ')) {
            $recvLines++
        }
        elseif ($message.StartsWith('exception')) {
            $kind = $message
            if ($kind.Length -gt 80) { $kind = $kind.Substring(0, 80) }
            if ($exceptions.ContainsKey($kind)) { $exceptions[$kind]++ } else { $exceptions[$kind] = 1 }
        }
        continue
    }

    $trimmed = $message.Trim()
    if ($id -eq 'SiteLongitude Get' -and $trimmed -eq '0') { $failed['SiteLongitude 0']++ }
    if ($id -eq 'SiteLatitude Get' -and $trimmed -eq '0') { $failed['SiteLatitude 0']++ }
    if ($id -eq 'SideOfPier Get' -and ($trimmed -eq 'Unknown')) { $failed['SideOfPier Unknown']++ }
    if ($id.StartsWith('GuideRate') -and $trimmed -eq '0') { $failed['GuideRate 0']++ }

    if ($previousCallMs -ge 0) {
        $delta = $ms - $previousCallMs
        if ($delta -lt 0) { $delta += 86400000 }
        if (-not ($id -eq $previousCallId -and $delta -eq 0)) {
            if (-not $durations.ContainsKey($id)) { $durations[$id] = New-Object System.Collections.Generic.List[double] }
            $durations[$id].Add($delta)
        }
    }
    $previousCallMs = $ms
    $previousCallId = $id
}

if ($parsed -eq 0) {
    'no log lines in range'
    return
}

$spanMs = $lastMs - $firstMs
if ($spanMs -lt 0) { $spanMs += 86400000 }
if ($spanMs -le 0) { $spanMs = 1 }
$spanSeconds = $spanMs / 1000.0

'log: {0}' -f $Path
'from offset {0}, {1} lines, {2:N0} s ({3:N2} h)' -f $StartOffset, $parsed, $spanSeconds, ($spanSeconds / 3600)
'log rate: {0:N1} lines/s; mount replies: {1:N1}/s' -f ($parsed / $spanSeconds), ($recvLines / $spanSeconds)
''

$rows = foreach ($id in $durations.Keys) {
    $all = $durations[$id].ToArray()
    [Array]::Sort($all)
    $burst = @($all | Where-Object { $_ -lt $BurstGapMs })
    $burstSum = 0.0
    foreach ($value in $burst) { $burstSum += $value }
    [pscustomobject]@{
        Call     = $id
        Blocking = $blocking -contains $id
        Count    = $all.Length
        PerSec   = $all.Length / $spanSeconds
        Median   = Get-Percentile $all 0.5
        P90      = Get-Percentile $all 0.9
        P99      = Get-Percentile $all 0.99
        Slow     = @($all | Where-Object { $_ -ge 900 -and $_ -lt 1500 }).Count
        BurstSum = $burstSum
        Share    = $burstSum / $spanMs * 100
    }
}

'time per call = gap since the previous client call, counted only when under {0} ms' -f $BurstGapMs
'{0,-27} {1,2} {2,7} {3,7} {4,7} {5,7} {6,7} {7,6} {8,8}' -f 'call', 'B', 'count', 'per s', 'median', 'p90', 'p99', '~1 s', 'of wall'
foreach ($row in ($rows | Sort-Object BurstSum -Descending | Select-Object -First $Top)) {
    $flag = ''
    if ($row.Blocking) { $flag = '*' }
    '{0,-27} {1,2} {2,7} {3,7:N2} {4,7:N0} {5,7:N0} {6,7:N0} {7,6} {8,7:N1}%' -f $row.Call, $flag, $row.Count, $row.PerSec, $row.Median, $row.P90, $row.P99, $row.Slow, $row.Share
}
''

$blockingRows = @($rows | Where-Object { $_.Blocking })
$blockingSum = 0.0
$blockingCount = 0
foreach ($row in $blockingRows) { $blockingSum += $row.BurstSum; $blockingCount += $row.Count }
'blocking getters (*): {0:N2} calls/s, {1:N0} s inside them = {2:N1}% of wall time' -f ($blockingCount / $spanSeconds), ($blockingSum / 1000), ($blockingSum / $spanMs * 100)
''

'wrong values returned after a missed reply:'
foreach ($key in ($failed.Keys | Sort-Object)) { '  {0}: {1}' -f $key, $failed[$key] }
''

$exceptionTotal = 0
foreach ($value in $exceptions.Values) { $exceptionTotal += $value }
'logged exceptions in the receive thread: {0}' -f $exceptionTotal
foreach ($entry in ($exceptions.GetEnumerator() | Sort-Object Value -Descending | Select-Object -First 8)) { '  {0,6}  {1}' -f $entry.Value, $entry.Key }
