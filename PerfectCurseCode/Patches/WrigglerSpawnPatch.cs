using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;

namespace PerfectCurse.Patches;

// 原版 Wriggler 的 INIT_MOVE 仅匹配 wriggler1~4 槽位，在普通战斗召唤时会因无匹配分支抛异常；末尾补一条兜底分支
[HarmonyPatch(typeof(Wriggler), "GenerateMoveStateMachine")]
public static class WrigglerSpawnPatch
{
    [HarmonyPostfix]
    private static void Postfix(MonsterMoveStateMachine __result)
    {
        if (__result.States.TryGetValue("INIT_MOVE", out var initState)
            && initState is ConditionalBranchState branch
            && __result.States.TryGetValue("NASTY_BITE_MOVE", out var biteMove))
        {
            branch.AddState(biteMove, () => true);
        }
    }
}
