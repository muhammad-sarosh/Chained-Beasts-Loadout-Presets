from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import hashlib
import json
import re
import sys

root = Path(__file__).resolve().parent
base = root.parent / "Chained Beasts Mod 2" / "CouchOnline-0.2.5.zip"
manifest = json.loads((root / "mod.json").read_bytes())
version = manifest["version"]
if not re.fullmatch(r"[0-9]+\.[0-9]+\.[0-9]+", version):
    raise ValueError("Expected a three-part version in mod.json")
source = (root / "Plugin.cs").read_text(encoding="utf-8-sig")
if not re.search(r'BepInPlugin\("chainedbeasts\.presets",\s*"[^"]+",\s*"' + re.escape(version) + r'"\)', source):
    raise ValueError("Plugin.cs and mod.json versions differ")
plugin = "BepInEx/plugins/ChainedBeasts.Presets.dll"
out = root / f"ChainedBeasts-Presets-{version}-Standalone.zip"
def digest(data):
    return hashlib.sha256(data).hexdigest()

# BeastManager handles the loader. Only ship the plugin, manifest and library icon.
asset = f"ChainedBeasts-Presets-{version}.zip"
if manifest["updates"]["asset"].replace("{version}", version) != asset:
    raise ValueError("Update asset pattern does not match the release filename")
entries = {
    "mod.json": (root / "mod.json").read_bytes(),
    plugin: (root / Path(plugin).name).read_bytes(),
    "icon.png": (root / "icon.png").read_bytes(),
}
with ZipFile(root / asset, "w", ZIP_DEFLATED) as archive:
    for name, content in entries.items():
        archive.writestr(name, content)
with ZipFile(root / asset) as archive:
    if archive.namelist() != list(entries) or any(archive.read(n) != b for n, b in entries.items()):
        raise ValueError("Mod manager package verification failed")
print(asset, "verified for BeastManager")
if "--manager-only" in sys.argv:
    sys.exit(0)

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
    data = entries[plugin]
    hashes[plugin] = digest(data)
    dest.writestr("Payload/" + plugin, data)
    dest.writestr("Payload.json", json.dumps(hashes))
    for name in ["Install.cmd","Install.ps1","Backup.ps1","Install.sh","InstallLinux.py","PreviousVersions.txt","README.md"]:
        dest.write(root / name, name)
with ZipFile(out) as archive:
    if archive.testzip() or len(archive.namelist()) != len(hashes)+8:
        raise ValueError("Package verification failed")
    print(out.name, len(hashes)-1, "shared files and one Presets plugin")
