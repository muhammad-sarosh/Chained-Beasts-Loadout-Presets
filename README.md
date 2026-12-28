# Chained Beasts Presets 1.3.1

## Install

Close Chained Beasts. With BepInEx 6 Unity IL2CPP installed, extract the release ZIP into the game folder. The only plugin it adds is BepInEx/plugins/ChainedBeasts.Presets.dll. Keep Couch Online installed alongside it. To uninstall, remove just the Presets DLL.

Tested with Chained Beasts 1.3.1, BepInEx 6.0.0-be.794 and Couch Online 0.2.5. The local tests covered solo and two local players. Remote multiplayer remains unverified.

## Use

Join the character lobby and click **Presets** or press **F6** before readying up. Click the right stick (R3) on any controller when playing solo or an assigned controller in local multiplayer to open for its player. Use the left stick or D-pad, A to select and B to go back. Type names on the keyboard. Keyboard and mouse use their assigned local player, falling back to the first available player if unassigned. With multiple local players, select the player number to cycle through seats. Press A on a highlighted preset to equip it directly. Clicking a preset or pressing Enter on it only selects it for preview. Press Right on a preset or Up from the bottom row to reach Equip. Left returns to the selected preset. You can also use the mouse or Tab, arrows and Enter. Escape cancels an edit or closes the panel. Confirm deletion with the mouse or controller.

* **New preset** saves the currently equipped beast, variant, gender, colour, outfit and each tattoo slot, including gaps. Type a name of up to 26 characters. The library has five entries per page and no fixed preset limit. Changing pages focuses the first preset on the new page.
* Select a preset to inspect its contents. **Equip** sends the selections through the game's normal lobby actions. Wait for confirmation before readying up. If the lobby rejects a choice, earlier changes may remain. Check the build before proceeding.
* **Replace** updates the selected preset with the current build while keeping its name. **Rename** edits only the name. **Delete** asks for confirmation.

The local seats share BepInEx/config/chainedbeasts.presets.v1.json. The previous revision is kept as a .bak file. Presets do not include difficulty, player identity, checkpoint state or progression. The panel is disabled during checkpoint restoration and launch.

## Development

Run Build.ps1 in PowerShell with .NET installed. The script uses the existing Roslyn compiler under the sibling Chained Beasts Mod 2 folder and references from the local Smoke game copy. These dependencies are excluded from Git. Package.ps1 rebuilds and packages the release. Test.ps1 runs a separate automated two-seat game session in Smoke with Steam save writes suppressed. Only run it with a dedicated test copy and Steam signed in. The release contains no automated lobby driver or Steam patches.
