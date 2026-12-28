from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import hashlib
import json

root = Path(__file__).resolve().parent
base = root.parent / "Chained Beasts Mod 2" / "CouchOnline-0.2.5.zip"
version = (root / "README.md").read_text(encoding="utf-8-sig").splitlines()[0].split()[-1]
plugin = "BepInEx/plugins/ChainedBeasts.Presets.dll"
out = root / f"ChainedBeasts-Presets-{version}-Standalone.zip"
def digest(data):
    return hashlib.sha256(data).hexdigest()

if digest(base.read_bytes()) != "75dd0997479f30b20b2d4432f5dc3bfa056a50f66b0a0cb7fcf1aea86b6ad224":
    raise ValueError("Expected the verified Couch Online 0.2.5 release")
with ZipFile(base) as source, ZipFile(out, "w", ZIP_DEFLATED, compresslevel=3) as dest:
    hashes = json.loads(source.read("Payload.json"))
    del hashes["BepInEx/plugins/ChainedBeasts.CouchOnline.dll"]
    for path, expected in hashes.items():
        if path.startswith("BepInEx/plugins/"):
            raise ValueError(path)
        data = source.read("Payload/" + path)
        if digest(data) != expected:
            raise ValueError(path)
        dest.writestr("Payload/" + path, data)
    data = (root / Path(plugin).name).read_bytes()
    hashes[plugin] = digest(data)
    dest.writestr("Payload/" + plugin, data)
    dest.writestr("Payload.json", json.dumps(hashes))
    for name in ["Install.cmd","Install.ps1","Backup.ps1","Install.sh","InstallLinux.py","PreviousVersions.txt","README.md"]:
        dest.write(root / name, name)
with ZipFile(out) as archive:
    if archive.testzip() or len(archive.namelist()) != len(hashes)+8:
        raise ValueError("Package verification failed")
    print(out.name, len(hashes)-1, "shared files and one Presets plugin")
