# Builds ORBIT for SPT 5.0 and 4.1 from the one codebase and makes the release zips in dist\<spt>\.
#   .\build.ps1                           (both, each with the SPT folder in its path file, see below)
#   .\build.ps1 -Spt 4.1                  (only that one)
#   .\build.ps1 -Spt 5.0 -SPTPath D:\SPT
#   .\build.ps1 -Install                  (also copies the mod into the SPT folder)
#   .\build.ps1 -Spt 4.1 -BotFixes        (4.1 with the bot fixes made for 5.0 on: for testing, so no zip)
# Both DLLs are built against your SPT folder. Put its path in a file next to this script, spt-path.txt for 5.0 and
# spt41-path.txt for 4.1 (neither is in git), or give it with -SPTPath. It needs Fika installed: its part of ORBIT is
# built into ORBIT.dll, and there's no zip without it.
param(
    [ValidateSet('5.0', '4.1')] [string[]] $Spt = @('5.0', '4.1'),
    [string] $SPTPath = '',
    [switch] $Install,
    [switch] $BotFixes
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot

# more than one: this script again for each, so a build never has the other's settings
if ($Spt.Count -gt 1) {
    if ($SPTPath) { throw '-SPTPath is one version''s folder: say which with -Spt 5.0 or -Spt 4.1.' }
    if ($BotFixes) { throw '-BotFixes is for 4.1 (5.0 always has them): add -Spt 4.1.' }
    foreach ($one in $Spt) { & $PSCommandPath -Spt $one -Install:$Install }
    return
}

$for = $Spt[0]
$five = $for -eq '5.0'
if ($BotFixes -and $five) { throw '-BotFixes is for 4.1: 5.0 always has them.' }

$pathName = if ($five) { 'spt-path.txt' } else { 'spt41-path.txt' }
$pathFile = Join-Path $root $pathName
if (-not $SPTPath -and (Test-Path -LiteralPath $pathFile)) { $SPTPath = (Get-Content -LiteralPath $pathFile -TotalCount 1).Trim() }
if (-not $SPTPath -or -not (Test-Path -LiteralPath (Join-Path $SPTPath 'EscapeFromTarkov_Data'))) {
    throw "Point the script at your SPT $for folder (the one with EscapeFromTarkov_Data in it): put its path in $pathName, or use -Spt $for -SPTPath D:\SPT."
}
$SPTPath = $SPTPath.TrimEnd('\', '/')
$isFive = Test-Path -LiteralPath (Join-Path $SPTPath 'BepInEx\core\BepInEx.Unity.IL2CPP.dll')
if ($five -and -not $isFive) { throw "$SPTPath isn't an SPT 5.0 folder (no BepInEx\core\BepInEx.Unity.IL2CPP.dll)." }
if (-not $five -and $isFive) { throw "$SPTPath is an SPT 5.0 folder, not a 4.1 one." }
if ($five -and -not (Test-Path -LiteralPath (Join-Path $SPTPath 'BepInEx\interop\Assembly-CSharp.dll'))) {
    throw "No BepInEx\interop in $SPTPath yet: start the game once, so BepInEx makes it, then build again."
}
if (-not (Test-Path -LiteralPath (Join-Path $SPTPath 'BepInEx\plugins\Fika\Fika.Core.dll'))) {
    throw "Fika isn't installed in $SPTPath, so ORBIT would be built without its Fika part. Install it and build again."
}

# the version is in three places
$line = if ($five) { 0 } else { 1 }
function Version([string] $file, [string] $pattern) {
    $found = [regex]::Matches([IO.File]::ReadAllText((Join-Path $root $file)), $pattern)
    if ($found.Count -ne 2) { throw "Expected a 5.0 and a 4.1 version in $file, found $($found.Count)." }
    $found[$line].Groups[1].Value
}
$version = Version 'Orbit\Plugin.cs' 'string ReleaseVersion = "([^"]+)"'
$others = @((Version 'Orbit.Server\ModMetadata.cs' 'SemVerVersion Version \{ get; init; \} = new\("([^"]+)"\)'),
            (Version 'Orbit.Server\Orbit.Server.csproj' '<Version [^>]*>([^<]+)</Version>'))
if (@($others | Where-Object { $_ -ne $version }).Count) { throw "The SPT $for version isn't the same everywhere: Plugin.cs $version, ModMetadata.cs and Orbit.Server.csproj $($others -join ', ')." }

# the SDK may be installed per-user, so it may not be on PATH
$userDotnet = if ($env:LOCALAPPDATA) { Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet\dotnet.exe' }
$dotnet = if ($userDotnet -and (Test-Path -LiteralPath $userDotnet)) { $userDotnet } else { 'dotnet' }

$build = if ($BotFixes) { '4.1-fixes' } else { $for }
$common = @('-c', 'Release', '--nologo', '-v', 'q', "-p:Spt=$for", "-p:SPTPath=$SPTPath", '-p:DeployOnBuild=false')
if ($BotFixes) { $common += '-p:BotFixes=true' }
Write-Host "Building ORBIT $version for SPT $for"
& $dotnet build (Join-Path $root 'Orbit\Orbit.csproj') @common
if ($LASTEXITCODE -ne 0) { throw 'The plugin didn''t build.' }
& $dotnet build (Join-Path $root 'Orbit.Server\Orbit.Server.csproj') @common
if ($LASTEXITCODE -ne 0) { throw 'The server mod didn''t build.' }

$client = Join-Path $root "Orbit\bin\$build\Release\ORBIT.dll"
$server = Join-Path $root "Orbit.Server\bin\$build\Release\Orbit.Server.dll"

# what a release must never have in it: a path from this PC, or no Fika part
$latin = [Text.Encoding]::GetEncoding(28591)
foreach ($dll in $client, $server) {
    $bytes = [IO.File]::ReadAllBytes($dll)
    foreach ($text in $latin.GetString($bytes), [Text.Encoding]::Unicode.GetString($bytes), [Text.Encoding]::Unicode.GetString($bytes, 1, $bytes.Length - 1)) {
        foreach ($path in $root, $SPTPath, $env:USERPROFILE) {
            if ($path -and $text.IndexOf($path, [StringComparison]::OrdinalIgnoreCase) -ge 0) { throw "$(Split-Path $dll -Leaf) has a path from this PC in it." }
        }
    }
}
if ($latin.GetString([IO.File]::ReadAllBytes($client)).IndexOf('ORBIT.Fika.Integration.dll', [StringComparison]::Ordinal) -lt 0) { throw 'ORBIT.dll was built without its Fika part.' }

# laid out like the SPT folder, so the zip can be extracted straight over it
$files = [ordered]@{
    'BepInEx/plugins/ORBIT/ORBIT.dll' = $client
    'BepInEx/plugins/ORBIT/LICENSE.txt' = Join-Path $root 'LICENSE'
    'SPT_Runtime/user/mods/ORBIT/Orbit.Server.dll' = $server
}
if ($BotFixes) { Write-Host "Built with the bot fixes (no zip): $client" }
else {
    $dist = Join-Path $root "dist\$for"
    New-Item -ItemType Directory -Force $dist | Out-Null
    $zip = Join-Path $dist "ORBIT-$version.zip"
    if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip }
    Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
    $archive = [IO.Compression.ZipFile]::Open($zip, 'Create')
    try {
        foreach ($name in $files.Keys) { [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $files[$name], $name) | Out-Null }
    }
    finally { $archive.Dispose() }
    Write-Host "Packed $zip"
}

if ($Install) {
    foreach ($name in $files.Keys) {
        $to = Join-Path $SPTPath $name
        New-Item -ItemType Directory -Force (Split-Path $to) | Out-Null
        try { Copy-Item -LiteralPath $files[$name] -Destination $to -Force -ErrorAction Stop }
        catch { throw "Couldn't copy $(Split-Path $to -Leaf) into $SPTPath. Close the game and the SPT server, then try again. ($($_.Exception.Message))" }
    }
    Write-Host "Installed in $SPTPath"
}
