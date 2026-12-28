param([switch]$Test)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$env:TEMP=$env:TMP=$env:DOTNET_CLI_HOME=$PSScriptRoot
$env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
$env:DOTNET_NOLOGO='1'
$compiler = Join-Path (Split-Path $PSScriptRoot) 'Chained Beasts Mod 2\tasks\netcore\bincore\csc.dll'
$refs = foreach ($file in Get-ChildItem Smoke\dotnet\*.dll) {
 try { [void][Reflection.AssemblyName]::GetAssemblyName($file.FullName);$file.FullName } catch {}
}
$refs += 'BepInEx.Core','BepInEx.Unity.IL2CPP','Il2CppInterop.Runtime','0Harmony' | ForEach-Object {"Smoke\BepInEx\core\$_.dll"}
$refs += 'Sonity.Public.Runtime','Sonity.Runtime','Assembly-CSharp','Unity.Netcode.Runtime','UnityEngine.CoreModule','Unity.InputSystem','UnityEngine.UI','UnityEngine.UIModule','Unity.TextMeshPro','UnityEngine.ScreenCaptureModule','UnityEngine.TextRenderingModule','Il2Cppmscorlib','Il2CppSystem.Core','Unity.Collections','UnityEngine.AudioModule','Cinemachine','UnityEngine.InputLegacyModule' | ForEach-Object {"Smoke\BepInEx\interop\$_.dll"}
$out='ChainedBeasts.Presets.dll'
if($Test){$out="Smoke\BepInEx\plugins\$out"}
$opts=@('-nostdlib+','-target:library','-langversion:latest',"-out:$out",'*.cs')
if($Test){$opts+='-define:TEST'}
$opts += $refs | ForEach-Object {'-r:"'+$_+'"'}
$opts | Set-Content compile.rsp
dotnet $compiler '@compile.rsp'
if($LASTEXITCODE){throw 'Build failed'}
