using HarmonyLib;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using PerfectCurse.Relics.Cursed;

namespace PerfectCurse.Patches;

[HarmonyPatch]
public static class CursedRelicDescriptionPatch
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(RelicModel), "get_Description")]
    private static bool DescriptionPrefix(RelicModel __instance, ref LocString __result)
    {
        if (__instance is not ICursedRelic { IsRevealed: false } cursedRelic)
            return true;

        __result = cursedRelic.DisguiseDescription;
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(RelicModel), "get_EventDescription")]
    private static bool EventDescriptionPrefix(RelicModel __instance, ref LocString __result)
    {
        if (__instance is not ICursedRelic { IsRevealed: false } cursedRelic)
            return true;

        __result = cursedRelic.DisguiseEventDescription;
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(RelicModel), "get_DynamicDescription")]
    private static bool DynamicDescriptionPrefix(RelicModel __instance, ref LocString __result)
    {
        if (__instance is not ICursedRelic { IsRevealed: false } cursedRelic)
            return true;

        __result = cursedRelic.DisguiseDynamicDescription;
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(RelicModel), "get_DynamicEventDescription")]
    private static bool DynamicEventDescriptionPrefix(RelicModel __instance, ref LocString __result)
    {
        if (__instance is not ICursedRelic { IsRevealed: false } cursedRelic)
            return true;

        __result = cursedRelic.DisguiseDynamicEventDescription;
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(RelicModel), "get_Flavor")]
    private static bool FlavorPrefix(RelicModel __instance, ref LocString __result)
    {
        if (__instance is not ICursedRelic { IsRevealed: false } cursedRelic)
            return true;

        __result = cursedRelic.DisguiseFlavor;
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(RelicModel), "get_HoverTip")]
    private static bool HoverTipPrefix(RelicModel __instance, ref HoverTip __result)
    {
        if (__instance is not ICursedRelic { IsRevealed: false } cursedRelic)
            return true;

        __result = cursedRelic.DisguiseHoverTip;
        return false;
    }

    // 在 BaseLib 的 ModSourceTooltip 之后执行：未揭露的诅咒遗物直接使用原版伪装遗物的 HoverTips，避免暴露“来自模组”
    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.HoverTips), MethodType.Getter)]
    private static void HoverTipsPostfix(RelicModel __instance, ref IEnumerable<IHoverTip> __result)
    {
        if (__instance is ICursedRelic { IsRevealed: false } cursedRelic)
            __result = cursedRelic.DisguiseHoverTips;
    }
}
