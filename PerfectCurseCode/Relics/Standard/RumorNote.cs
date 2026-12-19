using BaseLib.Utils;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(NecrobinderRelicPool))]
public sealed class RumorNote : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ExtraCards", 2m),
        new DynamicVar("ExtraRelics", 1m),
        new DynamicVar("PriceIncrease", 25m)
    ];

    public override decimal ModifyMerchantPrice(Player player, MerchantEntry entry, decimal cost)
    {
        if (player != Owner || !LocalContext.IsMe(Owner)) return cost;
        return Math.Ceiling(cost * (1m + DynamicVars["PriceIncrease"].BaseValue / 100m));
    }
}
