using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(NecrobinderRelicPool))]
public sealed class BreathOfDeath : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6m, ValueProp.Unpowered)];

    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext,
        Creature creature,
        CardModel? source,
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (wasRemovalPrevented
            || !creature.IsPet
            || creature.PetOwner != Owner
            || creature.Monster is not Osty)
        {
            return;
        }

        var combatState = Owner.Creature.CombatState;
        if (combatState is null) return;

        var enemy = Owner.RunState.Rng.CombatTargets.NextItem(combatState.HittableEnemies);
        if (enemy is null) return;

        Flash();
        await CreatureCmd.Damage(choiceContext, enemy, DynamicVars.Damage.BaseValue, ValueProp.Unpowered, Owner.Creature);
    }
}
