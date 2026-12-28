param([string]$GameDirectory)
$ErrorActionPreference = 'Stop'

if (!$GameDirectory) {
    $steam = (Get-ItemProperty 'HKCU:\Software\Valve\Steam').SteamPath
    $libraries = @($steam)
    $vdf = Get-Content "$steam\steamapps\libraryfolders.vdf" -Raw
    foreach ($match in [regex]::Matches($vdf, '"path"\s+"([^"]+)"')) {
        $libraries += $match.Groups[1].Value.Replace('\\','\')
    }
    foreach ($library in $libraries) {
        $candidate = Join-Path $library 'steamapps\common\Chained Beasts'
        if (Test-Path "$candidate\ChainedBeasts.exe") { $GameDirectory = $candidate; break }
    }
}
if (!$GameDirectory) { throw 'Could not locate the game. Supply -GameDirectory.' }
$game = (Resolve-Path -LiteralPath $GameDirectory).Path
if (Get-Process ChainedBeasts -ErrorAction SilentlyContinue) {
    throw 'Close Chained Beasts before installing.'
}
$hashes = @{
    'GameAssembly.dll' = 'AAF09F7000DA65742BF7F26CCCBB64D77DFDFCF829E373CE1F238598D111B1B3'
    'ChainedBeasts_Data\il2cpp_data\Metadata\global-metadata.dat' = '2EB1233FC429842679C84C427A8E64A2DA27AB8CCD289AF41F5AC58C96FF35BF'
}
foreach ($item in $hashes.Keys) {
    if ((Get-FileHash -LiteralPath "$game\$item").Hash -ne $hashes[$item]) { throw 'This package requires Chained Beasts 1.2.0, Steam build 27542405.' }
}
$payload = Join-Path $PSScriptRoot 'Payload'
$manifest = Get-Content -Raw -LiteralPath "$PSScriptRoot\Payload.json" | ConvertFrom-Json
$previousHashes = @(Get-Content -LiteralPath "$PSScriptRoot\PreviousVersions.txt")
$pluginPath = 'BepInEx\plugins\ChainedBeasts.Presets.dll'
$pending = @()
$upgrade = $null
$seenPlugin = $false
foreach ($entry in $manifest.PSObject.Properties) {
    $relative = $entry.Name.Replace('/','\')
    if ($relative -match '(^\\|:|(^|\\)\.\.(\\|$))') { throw 'Invalid package path.' }
    $source = Join-Path $payload $relative
    $target = Join-Path $game $relative
    if ((Get-FileHash -LiteralPath $source).Hash -ne $entry.Value) { throw "Damaged package file: $relative" }
    $item = [pscustomobject]@{Source=$source; Target=$target; Hash=$entry.Value; Name=$relative}
    if ($relative -eq $pluginPath) { $seenPlugin=$true }
    if (!(Test-Path -LiteralPath $target)) { $pending += $item; continue }
    $existing = (Get-FileHash -LiteralPath $target).Hash
    if ($existing -eq $entry.Value) { continue }
    if ($relative -eq 'BepInEx\config\BepInEx.cfg' -or $relative.StartsWith('BepInEx\interop\')) {
        # Keep user settings and assemblies generated locally by this game build.
        continue
    }
    if ($relative -eq $pluginPath -and $existing -in $previousHashes) {
        $previousHash = $existing
        $upgrade = $item
        continue
    }
    throw "Existing file differs: $relative. Nothing was installed. Keep your current files and check compatibility."
}
if (!$seenPlugin) { throw 'Missing Presets plugin in manifest.' }
if (!$pending.Count -and !$upgrade) { Write-Host 'Presets is already installed.'; return }
$backup = & "$PSScriptRoot\Backup.ps1"
Write-Host "Verified save backup in $backup"
$created = @()
try {
    foreach ($item in ($pending | Sort-Object { $_.Name -eq 'winhttp.dll' })) {
        [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($item.Target))
        [IO.File]::Copy($item.Source,$item.Target)
        $created += $item.Target
        if ((Get-FileHash -LiteralPath $item.Target).Hash -ne $item.Hash) { throw "Copy failed: $($item.Name)" }
    }
    if ($upgrade) {
        $temp = "$($upgrade.Target).$([guid]::NewGuid()).tmp"
        try {
            [IO.File]::Copy($upgrade.Source,$temp)
            if ((Get-FileHash -LiteralPath $temp).Hash -ne $upgrade.Hash -or
                (Get-FileHash -LiteralPath $upgrade.Target).Hash -ne $previousHash) { throw 'Plugin changed during upgrade.' }
            [IO.File]::Copy($upgrade.Target,"$backup\Presets-previous.dll")
            [IO.File]::Replace($temp,$upgrade.Target,[System.Management.Automation.Language.NullString]::Value)
        } finally {
            if (Test-Path -LiteralPath $temp) { Remove-Item -LiteralPath $temp }
        }
    }
} catch {
    foreach ($path in $created) { Remove-Item -LiteralPath $path -ErrorAction SilentlyContinue }
    throw
}
Write-Host 'Presets installed. Launch Chained Beasts through Steam.'
