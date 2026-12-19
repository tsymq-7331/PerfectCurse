using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(SilentRelicPool))]
public sealed class UnstableToxin : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PoisonPower>(3m)];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner) return;
        var combatState = Owner.Creature.CombatState;
        if (combatState is null) return;

        var targets = combatState.Creatures
            .Where(creature => creature.IsAlive
                && creature != Owner.Creature
                && (creature.IsEnemy || creature.IsPlayer))
            .ToList();

        if (targets.Count == 0) return;

        var target = Owner.RunState.Rng.CombatTargets.NextItem(targets);
        if (target is null) return;

        Flash();
        await PowerCmd.Apply<PoisonPower>(choiceContext, target, DynamicVars["PoisonPower"].BaseValue, Owner.Creature, null);
    }
}
