using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class CursedChandelier : CursedRoundEnergyRelic<Chandelier>
{
    public CursedChandelier() : base(3m, 3m) { }
    public override RelicRarity Rarity => RelicRarity.Rare;
}
