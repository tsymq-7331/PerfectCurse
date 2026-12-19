using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(RegentRelicPool))]
public sealed class SovereignsHeart : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ExtraCost", 1m),
        new DynamicVar("ExtraReplay", 1m)
    ];

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card.Owner != Owner
            || !card.Tags.Contains(CardTag.Minion)
            || card.EnergyCost.CostsX
            || originalCost < 0m)
        {
            return false;
        }

        modifiedCost = originalCost + DynamicVars["ExtraCost"].BaseValue;
        return true;
    }

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        if (card.Owner != Owner || !card.Tags.Contains(CardTag.Minion))
            return playCount;

        return playCount + DynamicVars["ExtraReplay"].IntValue;
    }
}
