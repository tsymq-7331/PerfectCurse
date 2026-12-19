using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using PerfectCurse.Relics.Standard;

namespace PerfectCurse.Patches;

[HarmonyPatch]
internal static class RumorNoteMerchantPatch
{
    private static readonly FieldInfo? CharCardsField =
        AccessTools.Field(typeof(MerchantInventory), "_characterCardEntries");

    private static readonly FieldInfo? RelicsField =
        AccessTools.Field(typeof(MerchantInventory), "_relicEntries");

    private static readonly FieldInfo? CharContainerField =
        AccessTools.Field(typeof(NMerchantInventory), "_characterCardContainer");

    private static readonly FieldInfo? RelicContainerField =
        AccessTools.Field(typeof(NMerchantInventory), "_relicContainer");

    [HarmonyPatch(typeof(MerchantInventory), nameof(MerchantInventory.Setup))]
    [HarmonyPostfix]
    private static void AddExtraMerchantStock(MerchantInventory __instance)
    {
        var player = __instance.Player;
        var rumorNote = player.Relics.OfType<RumorNote>().FirstOrDefault();
        if (rumorNote is null) return;

        if (CharCardsField?.GetValue(__instance) is List<MerchantCardEntry> charCards)
        {
            var pool = player.Character.CardPool.GetUnlockedCards(
                player.UnlockState, player.RunState.CardMultiplayerConstraint);
            CardType[] extraTypes = [CardType.Attack, CardType.Skill];

            foreach (var cardType in extraTypes)
            {
                var entry = new MerchantCardEntry(player, pool, cardType);
                entry.Populate(__instance);
                entry.CalcCost();
                charCards.Add(entry);
            }
        }

        if (RelicsField?.GetValue(__instance) is List<MerchantRelicEntry> relics)
        {
            var existingIds = relics
                .Select(entry => entry.Model?.Id)
                .OfType<ModelId>()
                .ToHashSet();

            var pulled = player.RelicGrabBag.PullFromFront(
                RelicRarity.Common,
                relic => !existingIds.Contains(relic.Id),
                player.RunState);

            if (pulled is not null)
            {
                var extraRelic = new MerchantRelicEntry(pulled, player);
                extraRelic.CalcCost();
                relics.Add(extraRelic);
            }
        }
    }

    [HarmonyPatch(typeof(NMerchantInventory), nameof(NMerchantInventory.Initialize))]
    [HarmonyPrefix]
    private static void EnsureExtraSlotNodes(NMerchantInventory __instance, MerchantInventory inventory)
    {
        EnsureSlotCount(CharContainerField?.GetValue(__instance) as Control, inventory.CharacterCardEntries.Count);
        EnsureSlotCount(RelicContainerField?.GetValue(__instance) as Control, inventory.RelicEntries.Count);
    }

    private static void EnsureSlotCount(Control? container, int requiredCount)
    {
        if (container is null || requiredCount <= 0) return;

        var currentCount = container.GetChildCount();
        if (currentCount <= 0 || currentCount >= requiredCount) return;

        var template = container.GetChild(currentCount - 1);
        for (var i = currentCount; i < requiredCount; i++)
        {
            var duplicate = template.Duplicate();
            if (duplicate is not null)
                container.AddChild(duplicate);
        }
    }
}
