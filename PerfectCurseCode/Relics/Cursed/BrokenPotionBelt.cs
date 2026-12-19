using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class BrokenPotionBelt : CursedRelic<PotionBelt>
{
    public override RelicRarity Rarity => RelicRarity.Common;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("PotionSlots", 2m)];

    public override async Task AfterObtained()
    {
        await base.AfterObtained();
        await PlayerCmd.GainMaxPotionCount(-DynamicVars["PotionSlots"].IntValue, Owner);
    }
}
