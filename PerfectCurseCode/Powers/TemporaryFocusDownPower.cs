using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace PerfectCurse.Powers;

public sealed class TemporaryFocusDownPower : PerfectCursePower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> creatures)
    {
        if (side != Owner.Side) return;

        var amount = Amount;
        await PowerCmd.Remove(this);
        if (amount > 0)
            await PowerCmd.Apply<FocusPower>(choiceContext, Owner, -amount, Owner, null);
    }
}
