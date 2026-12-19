using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using PerfectCurse.Cards.Curses;
using PerfectCurse.Relics.Cursed;

namespace PerfectCurse.Relics.Ancient;

[Pool(typeof(EventRelicPool))]
public sealed class NeowsHeartblood : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(100)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromCardWithCardHoverTips<Betrayal>();

    public override async Task AfterObtained()
    {
        Flash();
        await CardPileCmd.AddCurseToDeck<Betrayal>(Owner);
        await PlayerCmd.GainGold(DynamicVars.Gold.BaseValue, Owner);

        RelicRarity[] rarities = [RelicRarity.Common, RelicRarity.Uncommon, RelicRarity.Rare];
        foreach (var rarity in rarities)
        {
            var relic = RelicFactory.PullNextRelicFromFront(Owner, rarity, r => r is not ICursedRelic);
            if (relic is not null)
                await RelicCmd.Obtain(relic.ToMutable(), Owner);
        }

        var pool = Owner.Character.CardPool;
        List<Reward> rewards =
        [
            new CardReward(
                CardCreationOptions.ForNonCombatWithUniformOdds([pool], card => card.Rarity == CardRarity.Common),
                3,
                Owner),
            new CardReward(
                CardCreationOptions.ForNonCombatWithUniformOdds([pool], card => card.Rarity == CardRarity.Uncommon),
                3,
                Owner),
            new CardReward(
                CardCreationOptions.ForNonCombatWithUniformOdds([pool], card => card.Rarity == CardRarity.Rare),
                3,
                Owner)
        ];

        await RewardsCmd.OfferCustom(Owner, rewards);
    }
}
