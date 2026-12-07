# ModdedAchievements

Valheim mod: having mods installed no longer stops your Steam achievements.

The game turns achievements off when any mod marks the game as modded (`Game.isModded`), which many mods do. This mod ignores only that mark. Dev commands, carrying spawned items, or a world with cheat modifiers still stop achievements, as in the unmodded game.

It only affects your own game. Each player who wants achievements installs it; nothing goes on the server.

## Install

You need [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).

Download `ModdedAchievements-<version>.zip` from [Releases](../../releases), then:

- **r2modman / Thunderstore Mod Manager:** Settings > Import local mod, pick the zip.
- **Manual:** copy `plugins/ModdedAchievements.dll` from the zip into `BepInEx/plugins` of your Valheim folder.

Don't run it together with MySix Mods Not Cheating: both change the same check.

If the game's achievement check changes in an update, the mod doesn't patch it and writes an error to the BepInEx log. Mods then stop achievements again until the mod is updated.

## Settings

`BepInEx/config/rkmax.moddedachievements.cfg`, read again when you save the file:

- `Enabled` (true): turn it off to let mods stop achievements again.

## Build

```bash
dotnet build src/ModdedAchievements -c Release -p:OutputPath=$PWD/out/
bash scripts/package.sh   # makes dist/ModdedAchievements-<version>.zip
```

The build uses the game's assemblies from your Steam install (`ValheimDir`). Add `-p:Deploy=true` to also copy the DLL into your game's `BepInEx/plugins`.

## Credits

Based on [MySix Mods Not Cheating](https://thunderstore.io/c/valheim/p/MysixValheimMods/MySix_ModsNotCheating/) by MysixValheimMods: same idea and same patch point (`Achievements.IsCheatedAtAll` stops reading `Game.isModded`). The code was written again for this mod.
