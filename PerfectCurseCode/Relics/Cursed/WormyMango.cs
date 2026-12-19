using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class WormyMango : CursedMaxHpRelic<Mango>
{
    public WormyMango() : base(14m) { }
    public override RelicRarity Rarity => RelicRarity.Rare;
}
