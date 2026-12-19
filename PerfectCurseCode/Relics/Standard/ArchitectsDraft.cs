using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using PerfectCurse.Powers;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(DefectRelicPool))]
public sealed class ArchitectsDraft : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("SlotLoss", 1m),
        new DynamicVar("FocusGain", 1m)
    ];

    public override Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner && player.PlayerCombatState?.TurnNumber == 1)
            OrbCmd.RemoveSlots(Owner, DynamicVars["SlotLoss"].IntValue);

        return Task.CompletedTask;
    }

    public override async Task AfterOrbEvoked(
        PlayerChoiceContext choiceContext,
        OrbModel orb,
        IEnumerable<Creature> targets)
    {
        if (orb.Owner != Owner) return;

        Flash();
        var focus = DynamicVars["FocusGain"].BaseValue;
        await PowerCmd.Apply<FocusPower>(choiceContext, Owner.Creature, focus, Owner.Creature, null);
        await PowerCmd.Apply<TemporaryFocusDownPower>(choiceContext, Owner.Creature, focus, Owner.Creature, null);
    }
}
