using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class CursedLantern : CursedRoundEnergyRelic<Lantern>
{
    public CursedLantern() : base(1m, 1m) { }
    public override RelicRarity Rarity => RelicRarity.Common;
}
