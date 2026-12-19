using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class CursedStoneCalendar : CursedRelic<StoneCalendar>
{
    private const decimal DamageTurn = 7m;

    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Round", DamageTurn),
        new DynamicVar("Damage", 26m)
    ];

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> creatures)
    {
        if (side != Owner.Creature.Side || Owner.PlayerCombatState?.TurnNumber != DamageTurn) return;

        var targets = creatures.Where(creature => creature.Side == Owner.Creature.Side).ToArray();
        if (targets.Length == 0) return;

        Flash(targets);
        await CreatureCmd.Damage(
            choiceContext,
            targets,
            DynamicVars["Damage"].BaseValue,
            ValueProp.Unpowered,
            Owner.Creature);
    }
}
