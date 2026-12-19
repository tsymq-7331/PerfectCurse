using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.RelicPools;
using PerfectCurse.Cards.Curses;

namespace PerfectCurse.Relics.Ancient;

[Pool(typeof(EventRelicPool))]
public sealed class PreciousNecklace : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromCardWithCardHoverTips<Indoctrination>();

    public override async Task AfterObtained()
    {
        Flash();

        // 删去牌组中所有诅咒（包括带 Eternal 关键字的诅咒）
        var allCurses = Owner.Deck.Cards
            .Where(card => card.Type == CardType.Curse)
            .ToList();

        if (allCurses.Count > 0)
            await CardPileCmd.RemoveFromDeck(allCurses);

        await CardPileCmd.AddCurseToDeck<Indoctrination>(Owner);
    }
}
