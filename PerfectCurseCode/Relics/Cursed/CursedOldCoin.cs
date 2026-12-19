using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class CursedOldCoin : CursedRelic<OldCoin>
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(100)];

    public override async Task AfterObtained()
    {
        await base.AfterObtained();
        var loss = Math.Min(Owner.Gold, DynamicVars.Gold.IntValue);
        if (loss > 0)
            await PlayerCmd.LoseGold(loss, Owner);
    }
}
