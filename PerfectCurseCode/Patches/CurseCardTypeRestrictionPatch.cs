using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using PerfectCurse.Cards.Curses;
using PerfectCurse.Relics.Standard;

namespace PerfectCurse.Patches;

[HarmonyPatch]
internal static class CurseCardTypeRestrictionPatch
{
    private static MethodBase TargetMethod() => AccessTools.Method(
        typeof(CardModel),
        nameof(CardModel.CanPlay),
        [typeof(UnplayableReason).MakeByRefType(), typeof(AbstractModel).MakeByRefType()]);

    private static void Postfix(
        CardModel __instance,
        ref bool __result,
        ref UnplayableReason reason,
        ref AbstractModel? preventer)
    {
        if (!__instance.IsInCombat) return;

        var hand = __instance.Owner.PlayerCombatState?.Hand;
        if (hand is null || __instance.Pile != hand) return;

        // “唯一的契约”允许打出原本带有“不可打出”关键字的诅咒牌
        if (!__result
            && __instance.Type == CardType.Curse
            && reason == UnplayableReason.HasUnplayableKeyword
            && __instance.Owner.Relics.Any(relic => relic is SolePact))
        {
            __result = true;
            reason = UnplayableReason.None;
            preventer = null;
        }

        if (!__result) return;

        var priorityCurse = hand.Cards.FirstOrDefault(card => card is IPriorityCurse);
        if (priorityCurse is not null && __instance is not IPriorityCurse)
        {
            __result = false;
            reason = UnplayableReason.BlockedByCardLogic;
            preventer = priorityCurse;
            return;
        }

        var restrictingCurse = hand.Cards.FirstOrDefault(card =>
            card is ICardTypeRestriction restriction &&
            restriction.BlockedCardType == __instance.Type);
        if (restrictingCurse is null) return;

        __result = false;
        reason = UnplayableReason.BlockedByCardLogic;
        preventer = restrictingCurse;
    }
}
