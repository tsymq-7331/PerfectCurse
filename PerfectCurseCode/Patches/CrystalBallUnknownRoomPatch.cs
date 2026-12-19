using HarmonyLib;
using MegaCrit.Sts2.Core.Odds;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using PerfectCurse.Relics.Standard;

namespace PerfectCurse.Patches;

[HarmonyPatch(typeof(UnknownMapPointOdds), nameof(UnknownMapPointOdds.Roll))]
internal static class CrystalBallUnknownRoomPatch
{
    private static void Postfix(IRunState runState, ref RoomType __result)
    {
        if (__result != RoomType.Monster) return;

        var hasCrystalBall = runState.Players.Any(player =>
            player.Relics.Any(relic => relic is CrystalBall));

        if (hasCrystalBall)
            __result = RoomType.Elite;
    }
}
