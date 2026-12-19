using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using PerfectCurse.Powers;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class CursedAnchor : CursedRoundDexterityRelic<Anchor, CursedAnchorDexterityPower>
{
    public CursedAnchor() : base(1m, 1m) { }
    public override RelicRarity Rarity => RelicRarity.Common;
}
