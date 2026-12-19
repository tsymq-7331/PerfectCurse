using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class StoppedPendulum : CursedRelic<Pendulum>
{
    public override RelicRarity Rarity => RelicRarity.Common;
    public override bool ShowCounter => true;
    public override int DisplayAmount => TurnsSeen == 0 ? DynamicVars["Turns"].IntValue : TurnsSeen;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Turns", 3m),
        new DynamicVar("Cards", 1m)
    ];

    [SavedProperty]
    public int TurnsSeen { get; private set; }

    public override Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner) return Task.CompletedTask;

        TurnsSeen = (TurnsSeen + 1) % DynamicVars["Turns"].IntValue;
        InvokeDisplayAmountChanged();
        if (TurnsSeen == 0) Flash([Owner.Creature]);
        return Task.CompletedTask;
    }

    public override decimal ModifyHandDraw(Player player, decimal amount)
    {
        if (player != Owner || TurnsSeen != 0) return amount;
        return Math.Max(0m, amount - DynamicVars["Cards"].BaseValue);
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }
}
