using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(SharedRelicPool))]
public sealed class PestSpecimen : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Stacks", 1m)];

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || player.PlayerCombatState?.TurnNumber != 1) return;
        var combatState = Owner.Creature.CombatState;
        if (combatState is null) return;

        var stacks = DynamicVars["Stacks"].BaseValue;
        var everyone = combatState.Creatures
            .Where(creature => creature.IsAlive && (creature.IsPlayer || creature.IsEnemy))
            .ToList();

        if (everyone.Count == 0) return;

        Flash();
        foreach (var creature in everyone)
        {
            await PowerCmd.Apply<ShrinkPower>(choiceContext, creature, stacks, Owner.Creature, null);
            await PowerCmd.Apply<WeakPower>(choiceContext, creature, stacks, Owner.Creature, null);
            await PowerCmd.Apply<FrailPower>(choiceContext, creature, stacks, Owner.Creature, null);
        }
    }
}
