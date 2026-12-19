using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace MirroredSeed;

[ModInitializer("Initialize")]
public static class ModEntry
{
    internal const string ModId = "MirroredSeed";

    private static readonly Type[] PatchClasses =
    {
        typeof(PlayerInitializeSeedPatch),
        typeof(EventBeginPatch),
        typeof(RngPlayerConstructorPatch)
    };

    public static void Initialize()
    {
        MirrorSettings.Initialize();

        Harmony harmony = new Harmony(ModId);
        int applied = 0;
        foreach (Type patchClass in PatchClasses)
        {
            try
            {
                harmony.CreateClassProcessor(patchClass).Patch();
                applied++;
            }
            catch (Exception ex)
            {
                Log.Error($"[MirroredSeed] patch {patchClass.Name} failed: {ex.Message}");
            }
        }

        ModConfigBridge.DeferredRegister();
        Log.Info($"[MirroredSeed] loaded: {applied}/{PatchClasses.Length} patches applied");
    }
}
