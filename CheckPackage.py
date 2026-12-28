"""Exercise both installers in disposable fixtures, never the Steam installation."""
import hashlib
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import zipfile

root = Path(__file__).resolve().parent
version = (root / "README.md").read_text(encoding="utf-8-sig").splitlines()[0].split()[-1]
standalone = root / f"ChainedBeasts-Presets-{version}-Standalone.zip"
couch = root.parent / "Chained Beasts Mod 2" / "CouchOnline-0.2.5.zip"
plugin = "BepInEx/plugins/ChainedBeasts.Presets.dll"
other = "BepInEx/plugins/ChainedBeasts.CouchOnline.dll"
config = "BepInEx/config/BepInEx.cfg"
library = "BepInEx/config/chainedbeasts.presets.v1.json"
def sha(file):
    return hashlib.sha256(file.read_bytes()).digest()

with tempfile.TemporaryDirectory(dir=root) as tmp:
    work = Path(tmp)
    kit = work / "Standalone"
    second = work / "Couch"
    for z, dest in [(standalone, kit),(couch,second)]:
        with zipfile.ZipFile(z) as source:
            source.extractall(dest)
    def run(install, expect=True):
        if windows:
            # Mock the running-game check only inside this subprocess. All paths point to fixtures.
            cmd = ["powershell.exe","-NoProfile","-ExecutionPolicy","Bypass","-Command",
                   "$ErrorActionPreference='Stop'; Import-Module $PSHOME/Modules/Microsoft.PowerShell.Utility/Microsoft.PowerShell.Utility.psd1; function Get-Process {param($Name,$ErrorAction)}; & .\\Install.ps1 -GameDirectory $env:FIXTURE_GAME"]
        else:
            cmd = [sys.executable,"-B","InstallLinux.py",str(game)]
        result = subprocess.run(cmd,cwd=install,env=env,capture_output=True,text=True)
        if (result.returncode==0)!=expect or (not expect and "Existing file differs" not in result.stdout+result.stderr):
            raise RuntimeError(result.stdout+result.stderr)
    for windows in (True,False):
        label="Windows" if windows else "Proton installer logic"
        for order in ("Presets first","Couch first"):
            home = work / label / order
            game = home / "Chained Beasts"
            for name in ("ChainedBeasts.exe","GameAssembly.dll","ChainedBeasts_Data/il2cpp_data/Metadata/global-metadata.dat"):
                target=game/name
                target.parent.mkdir(parents=True,exist_ok=True)
                shutil.copyfile(root/"Smoke"/name,target)
            saves=(home if windows else home/"pfx/drive_c/users/steamuser")/"AppData/LocalLow/Featherweight Games/ChainedBeasts"
            saves.mkdir(parents=True)
            for file in ("SaveData","SaveDataPrivate"):
                (saves/file).write_text("fixture")
            env=dict(os.environ,USERPROFILE=str(home),TMP=str(home),TEMP=str(home),
                     STEAM_COMPAT_DATA_PATH=str(home),FIXTURE_GAME=str(game))
            env.pop("PSModulePath", None)
            if order=="Presets first":
                run(kit)
                assert not (game/other).exists()
                assert sha(game/plugin)==sha(kit/"Payload"/plugin)
                run(second)
            else:
                run(second)
                (game/library).write_text("original")
                (game/config).write_text("custom")
                with zipfile.ZipFile(root/"ChainedBeasts-Presets-1.3.0.zip") as old:
                    (game/plugin).write_bytes(old.read(plugin))
                run(kit)
                assert (game/config).read_text()=="custom" and (game/library).read_text()=="original"
            run(kit)
            assert sha(game/plugin)==sha(kit/"Payload"/plugin) and sha(game/other)==sha(second/"Payload"/other)
            assert (saves/"SaveData").read_text()=="fixture"
            assert list((kit/"Backups").glob("*/SaveData"))
            print(label,order,"passed",flush=True)
            if order=="Presets first":
                (game/"winhttp.dll").write_bytes(b"unknown")
                run(kit,False)
                assert (game/"winhttp.dll").read_bytes()==b"unknown"
                print(label,"conflict preserved",flush=True)



