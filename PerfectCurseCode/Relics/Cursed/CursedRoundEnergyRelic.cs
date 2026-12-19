using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace PerfectCurse.Relics.Cursed;

public abstract class CursedRoundEnergyRelic<TDisguise>(decimal round, decimal energyLoss)
    : CursedRelic<TDisguise>
    where TDisguise : RelicModel, new()
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Round", round),
        new DynamicVar("EnergyLoss", energyLoss)
    ];

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner || player.PlayerCombatState?.TurnNumber != DynamicVars["Round"].BaseValue) return;
        Flash([Owner.Creature]);
        await PlayerCmd.LoseEnergy(DynamicVars["EnergyLoss"].BaseValue, Owner);
    }
}
