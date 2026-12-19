using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class CursedBowlerHat : CursedRelic<BowlerHat>
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("GoldLoss", 25m)];

    public override decimal ModifyGoldGained(Player player, decimal amount)
    {
        if (player != Owner) return amount;
        return amount * (1m - DynamicVars["GoldLoss"].BaseValue / 100m);
    }

    public override Task AfterModifyingGoldGained(Player player, decimal amount)
    {
        if (player == Owner) Flash();
        return Task.CompletedTask;
    }
}
