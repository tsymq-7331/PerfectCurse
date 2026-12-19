using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace PerfectCurse.Powers;

public sealed class DissociationPower : PerfectCursePower
{
    private bool _isActive;
    private ConfusedPower? _appliedConfusion;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> creatures,
        ICombatState combatState)
    {
        if (side != Owner.Side || _isActive) return;

        _isActive = true;
        Flash();
        if (!Owner.HasPower<ConfusedPower>())
        {
            _appliedConfusion = await PowerCmd.Apply<ConfusedPower>(
                new ThrowingPlayerChoiceContext(),
                Owner,
                1m,
                Owner,
                null);
        }
    }

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> creatures)
    {
        if (side != Owner.Side || !_isActive) return;
        if (_appliedConfusion is not null && Owner.Powers.Contains(_appliedConfusion))
            await PowerCmd.Remove(_appliedConfusion);
        await PowerCmd.Remove(this);
    }
}
