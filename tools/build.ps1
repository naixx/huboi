[CmdletBinding()]
param(
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent

$msbuild = $null
$vswhere = 'C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe'
if (Test-Path $vswhere) {
    $msbuild = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
}
if (-not $msbuild) {
    $msbuild = Get-ChildItem 'C:\Program Files\JetBrains' -Directory -Filter 'JetBrains Rider*' -ErrorAction SilentlyContinue |
        Sort-Object Name -Descending |
        ForEach-Object { Join-Path $_.FullName 'tools\MSBuild\Current\Bin\MSBuild.exe' } |
        Where-Object { Test-Path $_ } |
        Select-Object -First 1
}
if (-not $msbuild) { throw 'MSBuild.exe not found (Visual Studio or Rider)' }

$project = Join-Path $repo 'src\ASCOM.HUBOI.Telescope\ASCOM.HUBOI.Telescope.csproj'
& $msbuild $project -restore -nologo -verbosity:minimal "-property:Configuration=$Configuration"
if ($LASTEXITCODE -ne 0) { throw "build failed with exit code $LASTEXITCODE" }

$output = Join-Path $repo "src\ASCOM.HUBOI.Telescope\bin\$Configuration"
Get-ChildItem $output -File | Select-Object Name, Length, LastWriteTime
