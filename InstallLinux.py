import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import sys
import tempfile

ROOT = Path(__file__).resolve().parent
PAYLOAD = ROOT / "Payload"
APP_ID = "3569420"
LAUNCH = 'WINEDLLOVERRIDES="winhttp.dll=n,b" %command%'


def libraries():
    home = Path.home()
    for base in (home / ".steam/steam", home / ".steam/root",
                 home / ".local/share/Steam", home / ".var/app/com.valvesoftware.Steam/data/Steam",
                 home / "snap/steam/common/.local/share/Steam"):
        if not base.is_dir():
            continue
        yield base
        config = base / "steamapps/libraryfolders.vdf"
        if config.is_file():
            for folder in re.findall(r'"path"\s+"([^"]+)"', config.read_text(encoding="utf-8")):
                yield Path(folder)


def digest(path):
    checksum = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            checksum.update(block)
    return checksum.hexdigest()


def backup(game):
    prefix = game.parent.parent / "compatdata" / APP_ID / "pfx"
    if os.environ.get("STEAM_COMPAT_DATA_PATH"):
        prefix = Path(os.environ["STEAM_COMPAT_DATA_PATH"]) / "pfx"
    saves = prefix / "drive_c/users/steamuser/AppData/LocalLow/Featherweight Games/ChainedBeasts"
    for name in ("SaveData", "SaveDataPrivate"):
        if not (saves / name).is_file():
            sys.exit(f"Missing {name} in {saves}. Launch the game once with Proton, close it and retry.")
    destination = ROOT / "Backups"
    destination.mkdir(exist_ok=True)
    folder = Path(tempfile.mkdtemp(prefix="ChainedBeasts-", dir=destination))
    for file in saves.iterdir():
        if file.is_file() and file.suffix.lower() != ".log":
            copy = folder / file.name
            shutil.copyfile(file, copy)
            if digest(copy) != digest(file):
                sys.exit(f"Backup verification failed for {file.name}")
    print("Verified backup:", folder)
    return folder


def install():
    if len(sys.argv) > 2:
        sys.exit('Usage: bash Install.sh ["/path/to/Chained Beasts"]')
    for process in Path("/proc").glob("[0-9]*/comm"):
        try:
            running = process.read_text(errors="replace").lower().startswith("chainedbeasts")
        except OSError:
            continue
        if running:
            sys.exit("Close Chained Beasts and retry.")
    games = [Path(sys.argv[1]).expanduser()] if len(sys.argv) == 2 else [
        base / "steamapps/common/Chained Beasts" for base in libraries()]
    matches = {game.absolute() for game in games if (game / "ChainedBeasts.exe").is_file()}
    if len({game.resolve() for game in matches}) != 1:
        sys.exit('Could not identify one game folder. Run bash Install.sh "/full/path/to/Chained Beasts"')
    game = next(iter(matches))
    print("Game:", game)
    for name, expected in {
        "GameAssembly.dll": "aaf09f7000da65742bf7f26cccbb64d77dfdfcf829e373ce1f238598d111b1b3",
        "ChainedBeasts_Data/il2cpp_data/Metadata/global-metadata.dat":
            "2eb1233fc429842679c84c427a8e64a2da27ab8ccd289af41f5ac58c96ff35bf"
    }.items():
        if digest(game / name) != expected:
            sys.exit("Requires Chained Beasts 1.2.0, Steam build 27542405.")
    files = json.loads((ROOT / "Payload.json").read_text())
    pending = []
    upgrade = None
    supported = set((ROOT / "PreviousVersions.txt").read_text().split())
    plugin_name = "BepInEx/plugins/ChainedBeasts.Presets.dll"
    if plugin_name not in files:
        sys.exit("Missing Presets plugin.")
    for name, expected in files.items():
        if Path(name).is_absolute() or ".." in Path(name).parts:
            sys.exit("Invalid package path.")
        if digest(PAYLOAD / name) != expected:
            sys.exit(f"Damaged package file: {name}. Extract the entire ZIP again.")
        target = game / name
        if target.is_symlink() or game.resolve() not in target.resolve().parents:
            sys.exit(f"Unexpected link: {target}")
        if target.exists():
            existing = digest(target)
            if existing == expected or name.startswith("BepInEx/interop/") or name == "BepInEx/config/BepInEx.cfg":
                continue
            if name == plugin_name and existing in supported:
                previous = existing
                upgrade = name
            elif existing != expected:
                sys.exit(f"Existing file differs: {target}. Installation stopped before copying.")
        else:
            pending.append(name)
    if pending or upgrade:
        folder = backup(game)
        created = []
        try:
            # Load the bootstrap DLL only after its dependencies are in place.
            for name in sorted(pending, key=lambda item: item == "winhttp.dll"):
                target = game / name
                target.parent.mkdir(parents=True, exist_ok=True)
                with (PAYLOAD / name).open("rb") as source, target.open("xb") as output:
                    created.append(target)
                    shutil.copyfileobj(source, output)
                if digest(target) != files[name]:
                    sys.exit(f"Copy verification failed: {name}")
            if upgrade:
                plugin = game / upgrade
                shutil.copyfile(plugin, folder / "Presets-previous.dll")
                with tempfile.TemporaryDirectory(dir=plugin.parent) as temp:
                    staged = Path(temp) / "plugin"
                    shutil.copyfile(PAYLOAD / upgrade, staged)
                    if digest(staged) != files[upgrade] or digest(plugin) != previous:
                        sys.exit("Plugin changed during upgrade.")
                    staged.replace(plugin)
        except BaseException:
            for target in reversed(created):
                target.unlink()
            raise
    print("Presets installed and verified.")
    print("Steam > Chained Beasts > Properties > General > Launch Options")
    print(LAUNCH)


if __name__ == "__main__":
    try:
        install()
    except OSError as error:
        sys.exit(f"Installation failed: {error}")


