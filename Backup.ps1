$ErrorActionPreference = 'Stop'
$source = Join-Path $env:USERPROFILE 'AppData\LocalLow\Featherweight Games\ChainedBeasts'
$backup = Join-Path $PSScriptRoot ('Backups\' + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
if (Get-Process ChainedBeasts -ErrorAction SilentlyContinue) { throw 'Close game before backing up.' }
New-Item -ItemType Directory -Path $backup | Out-Null
foreach ($file in Get-ChildItem -LiteralPath $source -File) {
    if ($file.Name -like '*.log') { continue }
    $copy = Join-Path $backup $file.Name
    Copy-Item -LiteralPath $file.FullName -Destination $copy
    if ((Get-FileHash $copy).Hash -ne (Get-FileHash $file.FullName).Hash) { throw "Backup mismatch $copy" }
}
if (!(Test-Path "$backup\SaveData") -or !(Test-Path "$backup\SaveDataPrivate")) { throw 'Missing save' }
$backup
