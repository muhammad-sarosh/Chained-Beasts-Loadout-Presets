# Chained Beasts Loadout Presets

![Build Presets in the Chained Beasts lobby showing five saved builds and the selected Armoured Rhino loadout](docs/loadout-presets.png)

## Install or update

Open the [latest Loadout Presets release](https://github.com/muhammad-sarosh/Chained-Beasts-Presets/releases/latest) to check game compatibility and download one of the two ZIPs under **Assets**.

### Chained Beasts Mod Manager

[Download BeastManager](https://github.com/muhammad-sarosh/BeastManager/releases/latest)

Choose the **ChainedBeasts-Presets** ZIP without the **Standalone** suffix. Close the game and import the ZIP directly into the manager's Library. Accept the loader prompt if needed and enable **Loadout Presets** in your profile. Use the manager's update check or import a newer release ZIP. Disabling or removing the plugin leaves your saved presets in place.

### Standalone installer

Choose the **ChainedBeasts-Presets** ZIP ending in **-Standalone.zip**. It includes BepInEx and works without the manager.

1. Launch the game once through Steam, then close it.
2. Extract the standalone ZIP into its own empty folder outside the game. Keep the entire folder together.
3. On Windows, run **Install.cmd**. On Linux or Steam Deck, use Proton, install Python and run `bash Install.sh` in the extracted directory. Set the game's Steam launch options to `WINEDLLOVERRIDES="winhttp.dll=n,b" %command%` on Proton.
4. After installation succeeds, start the game through Steam. Keep the installer's Backups folder for your verified save copies and any prior plugin.

Repeat with a fresh extraction for updates. The installer skips matching files, preserves BepInEx.cfg and locally generated interop assemblies, and stops on conflicting framework binaries or unrecognized Presets builds. It leaves other plugins and your preset library alone. If a conflict is reported, check the named file before proceeding. Never copy the entire Payload folder over a modified installation.

For an existing compatible BepInEx setup, you can also manually copy only the BepInEx folder from the manager ZIP into the game directory. To uninstall, remove only BepInEx/plugins/ChainedBeasts.Presets.dll. Keep the framework for any other mods.

## Use

Join the character lobby and click **Presets** or press **F6** before readying up. Click the right stick (R3) on any controller when playing solo or an assigned controller in local multiplayer to open for its player. Use the left stick or D-pad, A to select and B to go back. Type names on the keyboard. Keyboard and mouse use their assigned local player, falling back to the first available player if unassigned. With multiple local players, select the player number to cycle through seats. Press A on a highlighted preset to equip it directly. Clicking a preset or pressing Enter on it only selects it for preview. Press Right on a preset or Up from the bottom row to reach Equip. Left returns to the selected preset. You can also use the mouse or Tab, arrows and Enter. Escape cancels an edit or closes the panel. Confirm deletion with the mouse or controller.

* **New preset** saves the currently equipped beast, variant, gender, colour, outfit and each tattoo slot, including gaps. Type a name of up to 26 characters. The library has five entries per page and no fixed preset limit. Changing pages focuses the first preset on the new page.
* Select a preset to inspect its contents. **Equip** sends the selections through the game's normal lobby actions. Wait for confirmation before readying up. If the lobby rejects a choice, earlier changes may remain. Check the build before proceeding.
* **Replace** updates the selected preset with the current build while keeping its name. **Rename** edits only the name. **Delete** asks for confirmation.

Local players share the JSON file whose name starts with `chainedbeasts.presets.` in `BepInEx/config`. The previous revision is kept as a .bak file. Presets do not include difficulty, player identity, checkpoint state or progression. The panel is disabled during checkpoint restoration and launch.

## Better Eagle

Better Eagle is optional. In separate mode, a preset remembers which Eagle you chose for that player, even if the variant, outfit and tattoos are identical. Older presets use regular Eagle. To update one, choose Better Eagle in the lobby and use **Replace**.

When Better Eagle replaces the original Eagle, both kinds of preset use the enhanced Eagle. Without the mod, both use regular Eagle. Equipping a preset in either case leaves its saved choice intact for the next time you play in separate mode.

## Development

Run Build.ps1 in PowerShell with .NET installed. The script uses the existing Roslyn compiler under the sibling Couch Online project and references from the local Smoke game copy. These dependencies are excluded from Git. Run `./Package.ps1 -ManagerOnly` with Python to build the manager ZIP, or `./Package.ps1` to also build the standalone installer from the Couch Online release archive specified in `Package.py`. Use `-UseExistingPlugin` to repackage an already built release DLL unchanged. Keep the version in mod.json and Plugin.cs in sync. Publish the manager ZIP with the versioned filename declared by updates.asset. Run `python -B CheckManager.py` with the sibling manager source available to verify deployment in a disposable library. Add the SHA-256 of each released Presets DLL to PreviousVersions.txt before shipping the next update. Test.ps1 runs a separate automated two-seat game session in Smoke with Steam save writes suppressed. Only run it with a dedicated test copy and Steam signed in. The release contains no automated lobby driver or Steam patches.
