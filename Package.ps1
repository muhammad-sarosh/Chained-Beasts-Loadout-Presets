param([switch]$ManagerOnly, [switch]$UseExistingPlugin)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
if (!$UseExistingPlugin) { .\Build.ps1 }
$options = @()
if ($ManagerOnly) { $options += '--manager-only' }
python -B Package.py @options
if ($LASTEXITCODE) { throw 'Packaging failed' }
