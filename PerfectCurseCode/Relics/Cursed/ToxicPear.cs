using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class ToxicPear : CursedMaxHpRelic<Pear>
{
    public ToxicPear() : base(10m) { }
    public override RelicRarity Rarity => RelicRarity.Uncommon;
}
