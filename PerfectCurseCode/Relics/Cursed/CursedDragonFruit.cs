using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class CursedDragonFruit : CursedRelic<DragonFruit>
{
    public override RelicRarity Rarity => RelicRarity.Shop;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("MaxHpLoss", 1m)];

    public override async Task AfterGoldGained(Player player)
    {
        if (player != Owner) return;
        Flash();
        var newMaxHp = Math.Max(1m, Owner.Creature.MaxHp - DynamicVars["MaxHpLoss"].BaseValue);
        await CreatureCmd.SetMaxHp(Owner.Creature, newMaxHp);
    }
}
