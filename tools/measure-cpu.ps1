[CmdletBinding()]
param(
    [string]$Label = 'unlabeled',
    [int]$Seconds = 60,
    [string]$DriverProcess = 'ASCOM.HUBOI',
    [string[]]$OtherProcesses = @('NINA', 'phd2'),
    [string]$LogFilter = 'ASCOM.Hubo-i.*',
    [string]$OutDir = ''
)

$ErrorActionPreference = 'Stop'
if (-not $OutDir) { $OutDir = $PSScriptRoot }
if (-not $OutDir) { $OutDir = (Get-Location).Path }

$report = New-Object System.Collections.Generic.List[string]

function Add-Line([string]$Text = '') {
    $report.Add($Text)
    Write-Host $Text
}

function Get-ThreadTimes($Process) {
    $map = @{}
    foreach ($thread in $Process.Threads) {
        try {
            $wait = ''
            if ("$($thread.ThreadState)" -eq 'Wait') { $wait = "$($thread.WaitReason)" }
            $map[$thread.Id] = [pscustomobject]@{
                Id     = $thread.Id
                User   = $thread.UserProcessorTime.TotalMilliseconds
                Kernel = $thread.PrivilegedProcessorTime.TotalMilliseconds
                Start  = $thread.StartTime
                State  = "$($thread.ThreadState)"
                Wait   = $wait
            }
        }
        catch {
        }
    }
    $map
}

function Get-ProcessTimes([string]$Name) {
    $result = @{}
    foreach ($process in (Get-Process -Name $Name -ErrorAction SilentlyContinue)) {
        try {
            $result[$process.Id] = [pscustomobject]@{
                Id     = $process.Id
                Name   = $process.ProcessName
                User   = $process.UserProcessorTime.TotalMilliseconds
                Kernel = $process.PrivilegedProcessorTime.TotalMilliseconds
                Start  = $process.StartTime
            }
        }
        catch {
        }
    }
    $result
}

function Get-FileVersion([string]$Path) {
    if (Test-Path $Path) { return (Get-Item $Path).VersionInfo.ProductVersion }
    'not found'
}

function Get-SharedLength([string]$Path) {
    $stream = New-Object System.IO.FileStream($Path, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read, [System.IO.FileShare]::ReadWrite)
    try { return $stream.Length } finally { $stream.Dispose() }
}

Add-Type -Namespace HuboiMeasure -Name Window -MemberDefinition '[DllImport("user32.dll")] public static extern bool IsIconic(System.IntPtr window);'

$cores = [Environment]::ProcessorCount
$cpuName = (Get-CimInstance Win32_Processor | Select-Object -First 1).Name
$platform = Get-ItemProperty 'HKLM:\SOFTWARE\WOW6432Node\ASCOM\Platform' -ErrorAction SilentlyContinue

Add-Line ('label: {0}' -f $Label)
Add-Line ('time: {0}' -f (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'))
Add-Line ('machine: {0}, {1}, {2} logical processors' -f $env:COMPUTERNAME, $cpuName.Trim(), $cores)
Add-Line ('ASCOM Platform: {0} {1}' -f $platform.'Platform Name', $platform.'Platform Version')

$driver = Get-Process -Name $DriverProcess -ErrorAction SilentlyContinue | Sort-Object StartTime | Select-Object -First 1
if (-not $driver) {
    Add-Line ('process {0} is not running' -f $DriverProcess)
}
else {
    Add-Line ('driver: {0}, version {1}, pid {2}, started {3}' -f $driver.Path, (Get-FileVersion $driver.Path), $driver.Id, $driver.StartTime.ToString('yyyy-MM-dd HH:mm:ss'))
    $windowState = 'no window'
    if ($driver.MainWindowHandle -ne [IntPtr]::Zero) {
        $windowState = 'shown'
        if ([HuboiMeasure.Window]::IsIconic($driver.MainWindowHandle)) { $windowState = 'minimized' }
    }
    Add-Line ('driver window: "{0}", {1}' -f $driver.MainWindowTitle, $windowState)
}
foreach ($name in $OtherProcesses) {
    foreach ($process in (Get-Process -Name $name -ErrorAction SilentlyContinue)) {
        $version = ''
        try { $version = $process.MainModule.FileVersionInfo.ProductVersion } catch { }
        Add-Line ('client: {0} {1}, pid {2}, started {3}' -f $process.ProcessName, $version, $process.Id, $process.StartTime.ToString('yyyy-MM-dd HH:mm:ss'))
    }
}

$logPath = $null
$logLengthBefore = 0
$logsRoot = Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'ASCOM'
if (Test-Path $logsRoot) {
    $newest = Get-ChildItem $logsRoot -Directory -Filter 'Logs*' | ForEach-Object { Get-ChildItem $_.FullName -Filter $LogFilter -File } | Sort-Object CreationTime -Descending | Select-Object -First 1
    if ($newest) {
        $logPath = $newest.FullName
        $logLengthBefore = Get-SharedLength $logPath
    }
}

$allNames = @($DriverProcess) + $OtherProcesses
$before = @{}
foreach ($name in $allNames) { $before[$name] = Get-ProcessTimes $name }
$threadsBefore = @{}
if ($driver) {
    $threadsBefore = Get-ThreadTimes $driver
}

Add-Line ''
Add-Line ('sampling for {0} s ...' -f $Seconds)
$watch = [System.Diagnostics.Stopwatch]::StartNew()
Start-Sleep -Seconds $Seconds
$watch.Stop()
$elapsedMs = $watch.Elapsed.TotalMilliseconds

$after = @{}
foreach ($name in $allNames) { $after[$name] = Get-ProcessTimes $name }

Add-Line ''
Add-Line ('{0,-14} {1,7} {2,10} {3,10} {4,12} {5,12}' -f 'process', 'pid', 'user ms', 'kernel ms', '% of 1 core', '% of machine')
foreach ($name in $allNames) {
    foreach ($id in $after[$name].Keys) {
        if (-not $before[$name].ContainsKey($id)) { continue }
        $user = $after[$name][$id].User - $before[$name][$id].User
        $kernel = $after[$name][$id].Kernel - $before[$name][$id].Kernel
        $share = ($user + $kernel) / $elapsedMs * 100
        Add-Line ('{0,-14} {1,7} {2,10:N0} {3,10:N0} {4,11:N1}% {5,11:N1}%' -f $after[$name][$id].Name, $id, $user, $kernel, $share, ($share / $cores))
    }
}

if ($driver) {
    $driverAfter = Get-Process -Id $driver.Id -ErrorAction SilentlyContinue
    if ($driverAfter) {
        $threadsAfter = Get-ThreadTimes $driverAfter
        $firstStart = ($threadsAfter.Values | Sort-Object Start | Select-Object -First 1).Start
        $rows = foreach ($id in $threadsAfter.Keys) {
            $now = $threadsAfter[$id]
            $userBefore = 0.0
            $kernelBefore = 0.0
            $new = $true
            if ($threadsBefore.ContainsKey($id)) {
                $userBefore = $threadsBefore[$id].User
                $kernelBefore = $threadsBefore[$id].Kernel
                $new = $false
            }
            $role = ''
            if ($now.Start -eq $firstStart) { $role = 'main' }
            elseif ($new) { $role = 'new' }
            [pscustomobject]@{
                Id     = $id
                Role   = $role
                User   = $now.User - $userBefore
                Kernel = $now.Kernel - $kernelBefore
                Total  = ($now.User - $userBefore) + ($now.Kernel - $kernelBefore)
                State  = $now.State
                Wait   = $now.Wait
            }
        }
        Add-Line ''
        Add-Line ('driver threads: {0} now, {1} at start' -f $threadsAfter.Count, $threadsBefore.Count)
        Add-Line ('{0,7} {1,-5} {2,10} {3,10} {4,12}  {5}' -f 'thread', 'role', 'user ms', 'kernel ms', '% of 1 core', 'state')
        foreach ($row in ($rows | Sort-Object Total -Descending | Select-Object -First 15)) {
            Add-Line ('{0,7} {1,-5} {2,10:N0} {3,10:N0} {4,11:N1}%  {5} {6}' -f $row.Id, $row.Role, $row.User, $row.Kernel, ($row.Total / $elapsedMs * 100), $row.State, $row.Wait)
        }
    }
    else {
        Add-Line ''
        Add-Line 'the driver process exited during the sample'
    }
}

Add-Line ''
if ($logPath) {
    $logLengthAfter = Get-SharedLength $logPath
    Add-Line ('trace log: {0}' -f $logPath)
    Add-Line ('trace log size: {0:N1} MB, grew {1:N0} bytes during the sample ({2:N0} bytes/s)' -f ($logLengthAfter / 1MB), ($logLengthAfter - $logLengthBefore), (($logLengthAfter - $logLengthBefore) / ($elapsedMs / 1000)))
    $analyzer = Join-Path $PSScriptRoot 'analyze-log.ps1'
    if ((Test-Path $analyzer) -and $logLengthAfter -gt $logLengthBefore) {
        Add-Line ''
        foreach ($line in (& $analyzer -Path $logPath -StartOffset $logLengthBefore)) { Add-Line "$line" }
    }
}
else {
    Add-Line 'trace log: none found'
}

if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Force $OutDir | Out-Null }
$safeLabel = $Label -replace '[^A-Za-z0-9_.-]', '_'
$outFile = Join-Path $OutDir ('huboi-cpu_{0}_{1}_{2}.txt' -f $env:COMPUTERNAME, $safeLabel, (Get-Date -Format 'yyyyMMdd-HHmmss'))
[System.IO.File]::WriteAllLines($outFile, $report)
Write-Host ''
Write-Host ('report written to {0}' -f $outFile)
