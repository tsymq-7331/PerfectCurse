using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using PerfectCurse.Cards.Curses;

namespace PerfectCurse.Relics.Ancient;

[Pool(typeof(EventRelicPool))]
public sealed class SweetTea : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromCardWithCardHoverTips<Amnesia>()
            .Concat([HoverTipFactory.Static(StaticHoverTip.Transform)]);

    public override async Task AfterObtained()
    {
        Flash();

        var transformTargets = Owner.Deck.Cards
            .Where(card => card.IsTransformable)
            .Select(card => (
                Card: card,
                UpgradeLevel: card.CurrentUpgradeLevel,
                Enchantment: card.Enchantment,
                EnchantmentAmount: card.Enchantment?.Amount ?? 0))
            .ToList();

        if (transformTargets.Count > 0)
        {
            var transformations = transformTargets.Select(t => new CardTransformation(t.Card)).ToList();
            var results = await CardCmd.Transform(transformations, Owner.RunState.Rng.Niche, CardPreviewStyle.None);
            var resultList = results.ToList();

            for (var i = 0; i < resultList.Count && i < transformTargets.Count; i++)
            {
                var added = resultList[i].cardAdded;
                if (added is null) continue;

                var orig = transformTargets[i];
                for (var u = 0; u < orig.UpgradeLevel && added.IsUpgradable; u++)
                    CardCmd.Upgrade(added, CardPreviewStyle.None);

                if (orig.Enchantment is not null
                    && added.Enchantment is null
                    && orig.Enchantment.CanonicalInstance.CanEnchant(added))
                {
                    CardCmd.Enchant(orig.Enchantment.CanonicalInstance.ToMutable(), added, orig.EnchantmentAmount);
                }
            }
        }

        await CardPileCmd.AddCurseToDeck<Amnesia>(Owner);
    }

    public override decimal ModifyMaxEnergy(Player player, decimal amount) =>
        player == Owner ? amount + DynamicVars.Energy.BaseValue : amount;
}
