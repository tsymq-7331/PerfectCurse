using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace PerfectCurse.Relics.Cursed;

public abstract class CursedRoundDexterityRelic<TDisguise, TPower>(decimal round, decimal dexterityLoss)
    : CursedRelic<TDisguise>
    where TDisguise : RelicModel, new()
    where TPower : PowerModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Round", round),
        new DynamicVar("DexterityLoss", dexterityLoss)
    ];

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> creatures,
        ICombatState combatState)
    {
        if (side != Owner.Creature.Side || combatState.RoundNumber != DynamicVars["Round"].BaseValue) return;
        Flash([Owner.Creature]);
        await PowerCmd.Apply<TPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["DexterityLoss"].BaseValue,
            Owner.Creature,
            null);
    }
}
