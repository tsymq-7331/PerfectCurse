using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;
using PerfectCurse.Cards.Curses;
using PerfectCurse.Extensions;

namespace PerfectCurse.Events;

public sealed class WildForestSpring : PerfectCurseEvent
{
    public override ActModel[] Acts => [ModelDb.Act<Overgrowth>()];
    public override string? CustomInitialPortraitPath => "parasite.png".CardPortrait(big: true);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("MaxHpGain", 10m),
        new DynamicVar("AdroitAmount", 3m)
    ];

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        var hasUpgradedEquipment = RequiredOwner.Deck.Cards.Any(IsEligibleEquipment);
        var washOption = hasUpgradedEquipment
            ? Option(WashEquipment)
            : LockedOption("WASH_EQUIPMENT_LOCKED");

        return
        [
            Option(DrinkWater),
            Option(BatheInRiver),
            washOption
        ];
    }

    private async Task DrinkWater()
    {
        var owner = RequiredOwner;
        await CreatureCmd.GainMaxHp(owner.Creature, DynamicVars["MaxHpGain"].BaseValue);
        await CardPileCmd.AddCurseToDeck<Parasite>(owner);
        SetEventFinished(PageDescription("DRINK"));
    }

    private async Task BatheInRiver()
    {
        var owner = RequiredOwner;
        var prefs = new CardSelectorPrefs(
            new LocString("events", $"{Id.Entry}.removePrompt"), 2);
        var selected = (await CardSelectCmd.FromDeckForRemoval(owner, prefs)).ToList();
        if (selected.Count > 0)
            await CardPileCmd.RemoveFromDeck(selected);

        await CardPileCmd.AddCurseToDeck<Shame>(owner);
        SetEventFinished(PageDescription("BATHE"));
    }

    private async Task WashEquipment()
    {
        var owner = RequiredOwner;
        var eligibleCount = owner.Deck.Cards.Count(IsEligibleEquipment);
        var selectCount = Math.Min(2, eligibleCount);
        if (selectCount > 0)
        {
            var prefs = new CardSelectorPrefs(
                new LocString("events", $"{Id.Entry}.washPrompt"), 1, selectCount);
            var selected = (await CardSelectCmd.FromDeckGeneric(owner, prefs, IsEligibleEquipment)).ToList();
            foreach (var card in selected)
            {
                CardCmd.RemoveAllUpgrades(card);
                CardCmd.Enchant<Adroit>(card, DynamicVars["AdroitAmount"].BaseValue);
            }
        }

        await CardPileCmd.AddCurseToDeck<Rot>(owner);
        SetEventFinished(PageDescription("WASH"));
    }

    private static bool IsEligibleEquipment(CardModel card) =>
        card.IsUpgraded && card.Type is CardType.Attack or CardType.Skill;
}
