"""Exercise the sibling BeastManager engine without touching its real library."""
import json
import shutil
import sys
import tempfile
from pathlib import Path
from zipfile import ZipFile
from unittest.mock import patch

root = Path(__file__).resolve().parent
manager = root.parent / "Chained Beasts Mod Manager"
sys.path.insert(0, str(manager))
import engine

manifest = json.loads((root / "mod.json").read_bytes())
package = root / manifest["updates"]["asset"].format(version=manifest["version"])
dll = "BepInEx/plugins/ChainedBeasts.Presets.dll"
with ZipFile(package) as archive:
    assert sorted(archive.namelist()) == sorted(["icon.png", "mod.json", dll])
    assert archive.read(dll) == (root / Path(dll).name).read_bytes()
    assert archive.read("icon.png") == (root / "icon.png").read_bytes()

with tempfile.TemporaryDirectory(dir=root) as tmp:
    game = Path(tmp) / "game"
    game.mkdir()
    for name in ("ChainedBeasts.exe", "GameAssembly.dll", "ChainedBeasts_Data/il2cpp_data/Metadata/global-metadata.dat"):
        target = game / name
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(root / "Smoke" / name, target)
    with patch.object(engine, "detect", return_value=str(game)):
        lib = engine.Manager(Path(tmp) / "library")
    lib.save()
    (game / "doorstop_config.ini").write_bytes(b"enabled = true")
    config = game / "BepInEx/config/chainedbeasts.presets.v1.json"
    config.parent.mkdir(parents=True)
    config.write_bytes(b"[]")
    mod = lib.add(package.read_bytes(), manifest)
    assert mod == "presets" and lib.s["mods"][mod]["scope"] == "local"
    assert lib.read(lib.s["mods"][mod]["iconHash"]) == (root / "icon.png").read_bytes()
    lib.active.append(mod)
    lib.apply()
    assert (game / dll).read_bytes() == (root / Path(dll).name).read_bytes()
    couch = lib.add((manager / "dist/couch-online.zip").read_bytes())
    lib.active.append(couch)
    lib.apply()
    other = game / "BepInEx/plugins/ChainedBeasts.CouchOnline.dll"
    original = other.read_bytes()
    eagle_package = root.parent / "Chained Beasts Better Eagle" / "BetterEagle-0.3.5.zip"
    if eagle_package.exists():
        eagle = lib.add(eagle_package.read_bytes())
        lib.active.append(eagle)
        lib.apply()
        eagle_dll = game / "BepInEx/plugins/chainedbeasts.bettereagle/BetterEagle.dll"
        assert eagle_dll.is_file() and (game / dll).is_file()
        lib.active.remove(eagle)
        lib.apply()
        assert not eagle_dll.exists() and (game / dll).is_file()
        print("Passed Better Eagle enable and disable alongside Couch Online")
    lib.active.remove(mod)
    lib.apply()
    assert not (game / dll).exists() and other.read_bytes() == original
    lib.active.append(mod)
    lib.apply()
    assert (game / dll).exists() and config.read_bytes() == b"[]"
    assert not (game / "mod.json").exists() and not (game / "icon.png").exists()
    print("Passed manager import, icon, deployment, coexistence, disable and re-enable")
