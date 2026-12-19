using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace PerfectCurse.Powers;

public sealed class AssimilationPower : PerfectCursePower
{
    // 跨实例防重入深度：防止联机下“玩家A受伤 -> 敌人受伤 -> 队友B受伤”的二次传导以及敌我死循环
    private static int _mirrorDepth;

    private readonly HashSet<Player> _linkedPlayers = [];
    private bool _isActive;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;

    public void LinkPlayer(Player player) => _linkedPlayers.Add(player);

    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> creatures,
        ICombatState combatState)
    {
        if (side == CombatSide.Player) _isActive = true;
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
        // TotalDamage = BlockedDamage + UnblockedDamage，因此完全被格挡的攻击也会同步等量可格挡伤害
        if (!_isActive || _mirrorDepth > 0 || target != Owner || result.TotalDamage <= 0m) return;
        var combatState = Owner.CombatState;
        if (combatState is null) return;

        _mirrorDepth++;
        try
        {
            Flash();
            if (Owner.Side == CombatSide.Player)
            {
                foreach (var enemy in combatState.HittableEnemies.ToList())
                    await CreatureCmd.Damage(choiceContext, enemy, result.TotalDamage, ValueProp.Unpowered, Owner);
            }
            else if (Owner.Side == CombatSide.Enemy)
            {
                foreach (var player in _linkedPlayers.Where(p => p.Creature.IsAlive).ToList())
                    await CreatureCmd.Damage(choiceContext, player.Creature, result.TotalDamage, ValueProp.Unpowered, Owner);
            }
        }
        finally
        {
            _mirrorDepth--;
        }
    }

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> creatures)
    {
        if (side == CombatSide.Player && _isActive)
        {
            _linkedPlayers.Clear();
            await PowerCmd.Remove(this);
        }
    }
}
