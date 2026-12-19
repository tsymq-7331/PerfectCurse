using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class MoldyStrawberry : CursedMaxHpRelic<Strawberry>
{
    public MoldyStrawberry() : base(7m) { }
    public override RelicRarity Rarity => RelicRarity.Common;
}
