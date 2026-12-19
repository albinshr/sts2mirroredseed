using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;

namespace MirroredSeed;

[HarmonyPatch(typeof(Player), nameof(Player.InitializeSeed))]
internal static class PlayerInitializeSeedPatch
{
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo replacement = AccessTools.Method(typeof(MirrorSlot), nameof(MirrorSlot.ForNewRun))
            ?? throw new System.InvalidOperationException("MirrorSlot.ForNewRun not found");
        return MirrorSlotTranspiler.Replace(instructions, replacement, nameof(PlayerInitializeSeedPatch));
    }
}
