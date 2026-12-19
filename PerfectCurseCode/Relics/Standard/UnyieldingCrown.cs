using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using PerfectCurse.Powers;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(IroncladRelicPool))]
public sealed class UnyieldingCrown : PerfectCurseRelic
{
    private bool _triggeredThisCombat;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override Task BeforeCombatStart()
    {
        _triggeredThisCombat = false;
        return Task.CompletedTask;
    }

    public override bool ShouldDieLate(Creature creature)
    {
        if (creature == Owner.Creature && !_triggeredThisCombat)
            return false;

        return true;
    }

    public override async Task AfterPreventingDeath(Creature creature)
    {
        if (creature != Owner.Creature || _triggeredThisCombat) return;

        _triggeredThisCombat = true;
        Flash();

        if (Owner.Creature.MaxHp < 1)
            await CreatureCmd.SetMaxHp(Owner.Creature, 1m);

        await CreatureCmd.SetCurrentHp(Owner.Creature, 1m);
        await PowerCmd.Apply<UnyieldingInvinciblePower>(
            new HookPlayerChoiceContext(this, Owner, Owner.NetId, GameActionType.Combat),
            Owner.Creature,
            1m,
            Owner.Creature,
            null);
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _triggeredThisCombat = false;
        return Task.CompletedTask;
    }
}
