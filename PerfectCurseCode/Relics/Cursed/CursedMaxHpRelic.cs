using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace PerfectCurse.Relics.Cursed;

public abstract class CursedMaxHpRelic<TDisguise>(decimal maxHpLoss) : CursedRelic<TDisguise>
    where TDisguise : RelicModel, new()
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("MaxHpLoss", maxHpLoss)];

    public override async Task AfterObtained()
    {
        await base.AfterObtained();
        var newMaxHp = Math.Max(1m, Owner.Creature.MaxHp - DynamicVars["MaxHpLoss"].BaseValue);
        await CreatureCmd.SetMaxHp(Owner.Creature, newMaxHp);
    }
}
