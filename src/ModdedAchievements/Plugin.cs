using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace ModdedAchievements;

[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    public const string Guid = "rkmax.moddedachievements";
    public const string Name = "ModdedAchievements";
    public const string Version = "1.0.0";

    internal static ConfigEntry<bool> Enabled;
    internal static ManualLogSource Log;

    private static Plugin _instance;
    private static DateTime _configWrite;
    private Harmony _harmony;

    private void Awake()
    {
        _instance = this;
        Log = Logger;
        Enabled = Config.Bind("General", "Enabled", true,
            "Having mods installed does not stop achievements. Dev commands, carrying spawned items, " +
            "or a world with cheat modifiers still do, exactly as in the unmodded game.");
        _configWrite = ConfigWriteTime();

        _harmony = new Harmony(Guid);
        _harmony.PatchAll(typeof(Plugin).Assembly);
    }

    private void Update()
    {
        DateTime write = ConfigWriteTime();
        if (write == _configWrite)
            return;
        _configWrite = write;
        Config.Reload();
        Log.LogInfo("Config reloaded");
    }

    private void OnDestroy()
    {
        _harmony?.UnpatchSelf();
    }

    private static DateTime ConfigWriteTime()
    {
        string path = _instance.Config.ConfigFilePath;
        return File.Exists(path) ? File.GetLastWriteTimeUtc(path) : default;
    }
}

/// <summary>
/// Achievements.IsCheatedAtAll ORs the profile's used-cheats flag, cheated items, cheated world modifiers
/// and Game.isModded, which mods set as the game asks them to. Only the isModded read is neutralised.
/// </summary>
[HarmonyPatch(typeof(Achievements), nameof(Achievements.IsCheatedAtAll))]
internal static class IsCheatedAtAllPatch
{
    private static readonly FieldInfo IsModded = AccessTools.Field(typeof(Game), nameof(Game.isModded));

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var code = new List<CodeInstruction>(instructions);
        var original = new List<CodeInstruction>(code);

        int reads = 0;
        for (int i = 0; i < code.Count; i++)
        {
            if (code[i].LoadsField(IsModded))
            {
                reads++;
                code.Insert(++i, CodeInstruction.Call(typeof(IsCheatedAtAllPatch), nameof(Modded)));
            }
        }

        if (reads != 1)
        {
            Plugin.Log.LogError($"Achievements.IsCheatedAtAll reads Game.isModded {reads} times, expected 1. " +
                "Not patching: mods will stop achievements as in the unmodded game.");
            return original;
        }
        Plugin.Log.LogInfo("Patched Achievements.IsCheatedAtAll: mods no longer stop achievements");
        return code;
    }

    private static bool Modded(bool vanilla) => !Plugin.Enabled.Value && vanilla;
}
