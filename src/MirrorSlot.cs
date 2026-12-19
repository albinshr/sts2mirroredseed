using System.Linq;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Runs;

namespace MirroredSeed;

internal static class MirrorSlot
{
    public static int ForNewRun(IPlayerCollection players, Player player)
    {
        return GetSlot(players, player, MirrorSettings.EnabledForNewRun());
    }

    public static int ForSeededRun(IPlayerCollection players, Player player)
    {
        return GetSlot(players, player, HasMirroredSeed(players, player));
    }

    private static int GetSlot(IPlayerCollection players, Player player, bool mirror)
    {
        int slot = players.GetPlayerSlotIndex(player);
        if (!mirror || slot < 0)
        {
            return slot;
        }

        Player? source = players.Players.FirstOrDefault(candidate => candidate.Character.Id == player.Character.Id);
        if (source == null || ReferenceEquals(source, player))
        {
            return slot;
        }

        int sourceSlot = players.GetPlayerSlotIndex(source);
        return sourceSlot >= 0 ? sourceSlot : slot;
    }

    private static bool HasMirroredSeed(IPlayerCollection players, Player player)
    {
        if (player.PlayerRng.Seed == 0uL)
        {
            return false;
        }

        return players.Players.Any(candidate =>
            !ReferenceEquals(candidate, player) &&
            candidate.Character.Id == player.Character.Id &&
            candidate.PlayerRng.Seed == player.PlayerRng.Seed);
    }
}
