using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using PerfectCurse.Powers;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class CursedHelm : CursedRoundDexterityRelic<CaptainsWheel, CursedHelmDexterityPower>
{
    public CursedHelm() : base(3m, 3m) { }
    public override RelicRarity Rarity => RelicRarity.Rare;
}
