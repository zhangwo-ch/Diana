using System.Reflection;
using Godot.Bridge;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace Diana.Scripts;

[ModInitializer(nameof(Initialize))]
public class Entry
{
    private const string ModId = "Diana"; //At the moment, this is used only for the Logger and harmony names.
    private static bool _initialized;

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        if (_initialized) return;
        _initialized = true;
        ScriptManagerBridge.LookupScriptsInAssembly(typeof(Entry).Assembly);
        
        // var assembly = Assembly.GetExecutingAssembly();
        // ScriptManagerBridge.LookupScriptsInAssembly(assembly);
        new Harmony(ModId).PatchAll(Assembly.GetExecutingAssembly());
        Log.Info("[Diana] Mod initialized.");
    }
}