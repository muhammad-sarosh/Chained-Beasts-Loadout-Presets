$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
.\Build.ps1
New-Item -ItemType Directory -Force Release\BepInEx\plugins | Out-Null
Copy-Item ChainedBeasts.Presets.dll Release\BepInEx\plugins -Force
Copy-Item README.md Release\Presets-README.md -Force
Compress-Archive -Path Release\* -DestinationPath ChainedBeasts-Presets-1.3.1.zip -Force
$zip=[IO.Compression.ZipFile]::OpenRead("$PSScriptRoot\ChainedBeasts-Presets-1.3.1.zip")
try {
 $zip.Entries | Select-Object FullName,Length
 $entry=$zip.Entries | Where-Object Name -eq 'ChainedBeasts.Presets.dll'
 $stream=$entry.Open()
 try {
  if((Get-FileHash -InputStream $stream).Hash -ne (Get-FileHash ChainedBeasts.Presets.dll).Hash){throw 'Release mismatch'}
 }finally{$stream.Dispose()}
}finally{$zip.Dispose()}
python -B Package.py
if ($LASTEXITCODE) { throw 'Standalone packaging failed' }
