using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;

namespace MirroredSeed;

[HarmonyPatch]
internal static class RngPlayerConstructorPatch
{
    private static MethodBase TargetMethod()
    {
        return AccessTools.Constructor(typeof(Rng), new[] { typeof(Player), typeof(ModelId), typeof(ulong) })
            ?? throw new InvalidOperationException("Rng player constructor not found");
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo replacement = AccessTools.Method(typeof(MirrorSlot), nameof(MirrorSlot.ForSeededRun))
            ?? throw new InvalidOperationException("MirrorSlot.ForSeededRun not found");
        return MirrorSlotTranspiler.Replace(instructions, replacement, nameof(RngPlayerConstructorPatch));
    }
}
