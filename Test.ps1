$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
.\Build.ps1 -Test
.\Backup.ps1
$env:TEMP=$env:TMP=$PSScriptRoot
Start-Process -FilePath "$PSScriptRoot\Smoke\ChainedBeasts.exe" -WorkingDirectory "$PSScriptRoot\Smoke" -ArgumentList '-noaudio -monitor 2 -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile player.log' -WindowStyle Hidden -Wait
