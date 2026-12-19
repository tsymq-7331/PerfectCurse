using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(IroncladRelicPool))]
public sealed class EvilPact : PerfectCurseRelic
{
    private static int _mirrorDepth;
    private bool _triggeredThisTurn;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override Task BeforeCombatStart()
    {
        _triggeredThisTurn = false;
        return Task.CompletedTask;
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner) _triggeredThisTurn = false;
        return Task.CompletedTask;
    }

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? source,
        CardModel? cardSource)
    {
        if (_triggeredThisTurn || _mirrorDepth > 0 || target != Owner.Creature || result.TotalDamage <= 0m)
            return;

        var combatState = Owner.Creature.CombatState;
        if (combatState is null || combatState.CurrentSide != CombatSide.Player)
            return;

        _triggeredThisTurn = true;
        _mirrorDepth++;
        try
        {
            Flash();
            foreach (var enemy in combatState.HittableEnemies.ToList())
                await CreatureCmd.Damage(choiceContext, enemy, result.TotalDamage, ValueProp.Unpowered, Owner.Creature);
        }
        finally
        {
            _mirrorDepth--;
        }
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _triggeredThisTurn = false;
        return Task.CompletedTask;
    }
}
