using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(RegentRelicPool))]
public sealed class MortalStarSeed : PerfectCurseRelic
{
    private bool _isGrantingBonus;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("BonusStars", 1m),
        new DynamicVar("ExtraStarCost", 1m)
    ];

    public override async Task AfterStarsGained(int amount, Player gainer)
    {
        if (gainer != Owner || amount <= 0 || _isGrantingBonus) return;

        _isGrantingBonus = true;
        try
        {
            Flash();
            await PlayerCmd.GainStars(DynamicVars["BonusStars"].BaseValue, Owner);
        }
        finally
        {
            _isGrantingBonus = false;
        }
    }

    public override bool TryModifyStarCost(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card.Owner != Owner
            || card.HasStarCostX
            || (card.CanonicalStarCost <= 0 && originalCost <= 0m))
        {
            return false;
        }

        modifiedCost = originalCost + DynamicVars["ExtraStarCost"].BaseValue;
        return true;
    }
}
