using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Runs;

namespace MirroredSeed;

internal static class MirrorSlotTranspiler
{
    public static IEnumerable<CodeInstruction> Replace(
        IEnumerable<CodeInstruction> instructions,
        MethodInfo replacement,
        string patchName)
    {
        MethodInfo original = AccessTools.Method(typeof(IPlayerCollection), nameof(IPlayerCollection.GetPlayerSlotIndex))
            ?? throw new InvalidOperationException("IPlayerCollection.GetPlayerSlotIndex not found");
        int replacements = 0;

        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.Calls(original))
            {
                CodeInstruction replaced = new CodeInstruction(OpCodes.Call, replacement);
                replaced.labels.AddRange(instruction.labels);
                replaced.blocks.AddRange(instruction.blocks);
                replacements++;
                yield return replaced;
            }
            else
            {
                yield return instruction;
            }
        }

        if (replacements != 1)
        {
            throw new InvalidOperationException($"{patchName} expected 1 slot-index call, found {replacements}");
        }
    }
}
