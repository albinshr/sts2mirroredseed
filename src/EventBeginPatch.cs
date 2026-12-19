using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace MirroredSeed;

[HarmonyPatch]
internal static class EventBeginPatch
{
    private static MethodBase TargetMethod()
    {
        Type stateMachine = typeof(EventModel)
            .GetNestedTypes(BindingFlags.NonPublic)
            .FirstOrDefault(type => type.Name.StartsWith("<BeginEvent>d__", StringComparison.Ordinal))
            ?? throw new InvalidOperationException("EventModel.BeginEvent state machine not found");
        return AccessTools.Method(stateMachine, "MoveNext")
            ?? throw new InvalidOperationException("EventModel.BeginEvent MoveNext not found");
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo replacement = AccessTools.Method(typeof(MirrorSlot), nameof(MirrorSlot.ForSeededRun))
            ?? throw new InvalidOperationException("MirrorSlot.ForSeededRun not found");
        return MirrorSlotTranspiler.Replace(instructions, replacement, nameof(EventBeginPatch));
    }
}
