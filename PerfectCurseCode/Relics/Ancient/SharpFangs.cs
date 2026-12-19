using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using PerfectCurse.Cards.Curses;

namespace PerfectCurse.Relics.Ancient;

[Pool(typeof(EventRelicPool))]
public sealed class SharpFangs : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromCardWithCardHoverTips<Brutality>();

    public override async Task AfterObtained()
    {
        Flash();
        await CardPileCmd.AddCurseToDeck<Brutality>(Owner);

        var basicDefends = Owner.Deck.Cards
            .Where(card => card.Rarity == CardRarity.Basic && card.Tags.Contains(CardTag.Defend))
            .ToList();
        if (basicDefends.Count > 0)
            await CardPileCmd.RemoveFromDeck(basicDefends);

        var upgradableAttacks = Owner.Deck.Cards
            .Where(card => card.Type == CardType.Attack && card.IsUpgradable)
            .ToList();
        foreach (var attack in upgradableAttacks)
            CardCmd.Upgrade(attack, CardPreviewStyle.None);
    }
}
