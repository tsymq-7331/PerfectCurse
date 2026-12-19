using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class CursedCandelabra : CursedRoundEnergyRelic<Candelabra>
{
    public CursedCandelabra() : base(2m, 2m) { }
    public override RelicRarity Rarity => RelicRarity.Uncommon;
}
