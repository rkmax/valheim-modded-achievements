# ModdedAchievements

Get your Steam achievements back while playing with mods.

The game turns achievements off as soon as a mod says the game is modded, and many mods do. This mod ignores only that. Dev commands, carrying spawned items or a world with cheat modifiers still turn them off, like in the normal game.

Each player who wants achievements installs it. Nothing goes on the server.

## Install

You need [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).

Download `ModdedAchievements-<version>.zip` from [Releases](../../releases), then:

- **r2modman / Thunderstore Mod Manager:** Settings > Import local mod, pick the zip.
- **Manual:** copy `plugins/ModdedAchievements.dll` from the zip into `BepInEx/plugins` of your Valheim folder.

Don't run it together with MySix Mods Not Cheating: both change the same check.

If a game update changes the achievement check, the mod does nothing and writes an error to the BepInEx log. Achievements stay off until the mod is updated.

## Settings

`BepInEx/config/rkmax.moddedachievements.cfg`, read again when you save the file:

- `Enabled` (true): turn it off to let mods stop achievements again.

## Build

```bash
dotnet build src/ModdedAchievements -c Release -p:OutputPath=$PWD/out/
bash scripts/package.sh   # makes dist/ModdedAchievements-<version>.zip
```

The build uses the game's assemblies from your Steam install (`ValheimDir`). Add `-p:Deploy=true` to also copy the DLL into your game's `BepInEx/plugins`. Valheim installed somewhere else: add `-p:ValheimDir=<path to Valheim>`. `scripts/package.sh` needs bash (Linux, macOS or WSL).

## More mods

Part of [NO fun mods](https://rkmax.github.io/valheim-no-fun-mods/), the index of my Valheim mods: each one removes something the game makes you suffer.

## Credits

Based on [MySix Mods Not Cheating](https://thunderstore.io/c/valheim/p/MysixValheimMods/MySix_ModsNotCheating/) by MysixValheimMods: same idea, and it changes the same spot in the game. The code was written again for this mod.
