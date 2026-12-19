using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using PerfectCurse.Relics.Ancient;
using PerfectCurse.Relics.Cursed;

namespace PerfectCurse.Patches;

internal static class AncientEventsPatch
{
    private static readonly MethodInfo RelicOptionMethod =
        AccessTools.Method(typeof(AncientEventModel), "RelicOption", [typeof(RelicModel), typeof(string)])!;

    private static EventOption CreateAncientRelicOption<TRelic>(AncientEventModel ancient)
        where TRelic : RelicModel
    {
        var relic = ModelDb.Relic<TRelic>().ToMutable();
        return (EventOption)RelicOptionMethod.Invoke(ancient, [relic, "INITIAL"])!;
    }

    private static IEnumerable<EventOption> AppendToAllPossible<TRelic>(
        AncientEventModel ancient,
        IEnumerable<EventOption> existing)
        where TRelic : RelicModel
    {
        var targetId = ModelDb.Relic<TRelic>().Id;
        var list = existing.ToList();
        if (list.All(o => o.Relic?.Id != targetId))
            list.Add(CreateAncientRelicOption<TRelic>(ancient));
        return list;
    }

    private static IReadOnlyList<EventOption> PutFirstInitialOption<TRelic>(
        AncientEventModel ancient,
        IReadOnlyList<EventOption> existing)
        where TRelic : RelicModel
    {
        // 避免破坏 Blitz 等单选项特殊开局
        if (existing.Count < 2) return existing;

        var targetId = ModelDb.Relic<TRelic>().Id;
        if (ancient.Owner?.Relics.Any(r => r.Id == targetId) == true)
            return existing;

        var list = existing.ToList();
        var existingIdx = list.FindIndex(o => o.Relic?.Id == targetId);
        if (existingIdx >= 0)
        {
            if (existingIdx > 0)
            {
                var opt = list[existingIdx];
                list.RemoveAt(existingIdx);
                list.Insert(0, opt);
            }
            return list;
        }

        // 保持 3 个选项，使用确定性 Rng 与该先古原版遗物等概率轮换，命中时放在第 1 个选项
        var poolCount = Math.Max(existing.Count + 1, ancient.AllPossibleOptions.Count());
        if (ancient.Rng.NextInt(poolCount) >= existing.Count)
            return existing;

        list[0] = CreateAncientRelicOption<TRelic>(ancient);
        return list;
    }

    // 1. 涅奥（Neow）-> 捏奥心血（保持 3 个开局选项，仅参与第 3 个带代价槽位的随机抽取，与捏奥的骨骰一致）
    [HarmonyPatch(typeof(Neow), "get_AllPossibleOptions")]
    private static class NeowAllOptionsPatch
    {
        private static void Postfix(Neow __instance, ref IEnumerable<EventOption> __result) =>
            __result = AppendToAllPossible<NeowsHeartblood>(__instance, __result);
    }

    [HarmonyPatch(typeof(Neow), "GenerateInitialOptions")]
    private static class NeowInitialOptionsPatch
    {
        private static void Postfix(Neow __instance, ref IReadOnlyList<EventOption> __result)
        {
            if (__result.Count < 3) return;

            var targetId = ModelDb.Relic<NeowsHeartblood>().Id;
            if (__instance.Owner?.Relics.Any(r => r.Id == targetId) == true)
                return;

            if (__result.Any(o => o.Relic?.Id == targetId))
                return;

            // 使用事件确定性 Rng（联机同步）按 1/11 概率将第 3 个选项替换为捏奥心血，与原版 10 件带代价遗物等概率轮换
            if (__instance.Rng.NextInt(11) != 0)
                return;

            var list = __result.ToList();
            list[2] = CreateAncientRelicOption<NeowsHeartblood>(__instance);
            __result = list;
        }
    }

    // 2. 瓦库（Vakuu）-> 新约
    [HarmonyPatch(typeof(Vakuu), "get_AllPossibleOptions")]
    private static class VakuuAllOptionsPatch
    {
        private static void Postfix(Vakuu __instance, ref IEnumerable<EventOption> __result) =>
            __result = AppendToAllPossible<VakuusNewCovenant>(__instance, __result);
    }

    [HarmonyPatch(typeof(Vakuu), "GenerateInitialOptions")]
    private static class VakuuInitialOptionsPatch
    {
        private static void Postfix(Vakuu __instance, ref IReadOnlyList<EventOption> __result) =>
            __result = PutFirstInitialOption<VakuusNewCovenant>(__instance, __result);
    }

    // 3. 佩尔（Pael）-> 佩尔之心
    [HarmonyPatch(typeof(Pael), "get_AllPossibleOptions")]
    private static class PaelAllOptionsPatch
    {
        private static void Postfix(Pael __instance, ref IEnumerable<EventOption> __result) =>
            __result = AppendToAllPossible<PaelsHeart>(__instance, __result);
    }

    [HarmonyPatch(typeof(Pael), "GenerateInitialOptions")]
    private static class PaelInitialOptionsPatch
    {
        private static void Postfix(Pael __instance, ref IReadOnlyList<EventOption> __result) =>
            __result = PutFirstInitialOption<PaelsHeart>(__instance, __result);
    }

    // 4. 诺奴佩普（Nonupeipe / 最美丽的女人）-> 珍贵项链
    [HarmonyPatch(typeof(Nonupeipe), "get_AllPossibleOptions")]
    private static class NonupeipeAllOptionsPatch
    {
        private static void Postfix(Nonupeipe __instance, ref IEnumerable<EventOption> __result) =>
            __result = AppendToAllPossible<PreciousNecklace>(__instance, __result);
    }

    [HarmonyPatch(typeof(Nonupeipe), "GenerateInitialOptions")]
    private static class NonupeipeInitialOptionsPatch
    {
        private static void Postfix(Nonupeipe __instance, ref IReadOnlyList<EventOption> __result) =>
            __result = PutFirstInitialOption<PreciousNecklace>(__instance, __result);
    }

    // 5. 特兹卡塔拉（Tezcatara / 稻草人）-> 甘茗
    [HarmonyPatch(typeof(Tezcatara), "get_AllPossibleOptions")]
    private static class TezcataraAllOptionsPatch
    {
        private static void Postfix(Tezcatara __instance, ref IEnumerable<EventOption> __result) =>
            __result = AppendToAllPossible<SweetTea>(__instance, __result);
    }

    [HarmonyPatch(typeof(Tezcatara), "GenerateInitialOptions")]
    private static class TezcataraInitialOptionsPatch
    {
        private static void Postfix(Tezcatara __instance, ref IReadOnlyList<EventOption> __result) =>
            __result = PutFirstInitialOption<SweetTea>(__instance, __result);
    }

    // 6. 欧洛巴斯（Orobas / 大眼珠子）-> 棱晶
    [HarmonyPatch(typeof(Orobas), "get_AllPossibleOptions")]
    private static class OrobasAllOptionsPatch
    {
        private static void Postfix(Orobas __instance, ref IEnumerable<EventOption> __result) =>
            __result = AppendToAllPossible<PrismShard>(__instance, __result);
    }

    [HarmonyPatch(typeof(Orobas), "GenerateInitialOptions")]
    private static class OrobasInitialOptionsPatch
    {
        private static void Postfix(Orobas __instance, ref IReadOnlyList<EventOption> __result) =>
            __result = PutFirstInitialOption<PrismShard>(__instance, __result);
    }

    // 7. 坦克斯（Tanx / 狮子）-> 利齿
    [HarmonyPatch(typeof(Tanx), "get_AllPossibleOptions")]
    private static class TanxAllOptionsPatch
    {
        private static void Postfix(Tanx __instance, ref IEnumerable<EventOption> __result) =>
            __result = AppendToAllPossible<SharpFangs>(__instance, __result);
    }

    [HarmonyPatch(typeof(Tanx), "GenerateInitialOptions")]
    private static class TanxInitialOptionsPatch
    {
        private static void Postfix(Tanx __instance, ref IReadOnlyList<EventOption> __result) =>
            __result = PutFirstInitialOption<SharpFangs>(__instance, __result);
    }

    // 8. 达弗（Darv）-> 木马、诅咒之星（伪装为黑星）
    [HarmonyPatch(typeof(Darv), "get_AllPossibleOptions")]
    private static class DarvAllOptionsPatch
    {
        private static void Postfix(Darv __instance, ref IEnumerable<EventOption> __result)
        {
            __result = AppendToAllPossible<WoodenHorse>(__instance, __result);
            __result = AppendToAllPossible<CursedStar>(__instance, __result);
        }
    }

    [HarmonyPatch(typeof(Darv), "GenerateInitialOptions")]
    private static class DarvInitialOptionsPatch
    {
        private static void Postfix(Darv __instance, ref IReadOnlyList<EventOption> __result)
        {
            __result = PutFirstInitialOption<WoodenHorse>(__instance, __result);
            __result = TryInsertCursedStar(__instance, __result);
        }
    }

    private static IReadOnlyList<EventOption> TryInsertCursedStar(
        Darv darv,
        IReadOnlyList<EventOption> existing)
    {
        if (existing.Count < 2) return existing;

        var cursedStarId = ModelDb.Relic<CursedStar>().Id;
        if (darv.Owner?.Relics.Any(r => r.Id == cursedStarId) == true)
            return existing;
        if (existing.Any(o => o.Relic?.Id == cursedStarId))
            return existing;

        var poolCount = Math.Max(existing.Count + 1, darv.AllPossibleOptions.Count());
        if (darv.Rng.NextInt(poolCount) >= existing.Count)
            return existing;

        var list = existing.ToList();
        var blackStarId = ModelDb.Relic<MegaCrit.Sts2.Core.Models.Relics.BlackStar>().Id;
        var replaceIdx = list.FindIndex(o => o.Relic?.Id == blackStarId);
        if (replaceIdx < 0)
            replaceIdx = list.Count - 1;

        list[replaceIdx] = CreateAncientRelicOption<CursedStar>(darv);
        return list;
    }
}
