using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(EventRelicPool))]
public sealed class SovereignDiadem : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Event;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("StatGain", 3m),
        new DynamicVar("ExtraDraw", 1m),
        new DynamicVar("ExtraEnergy", 1m)
    ];

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || player.PlayerCombatState?.TurnNumber != 1) return;

        Flash();
        var statGain = DynamicVars["StatGain"].BaseValue;
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, statGain, Owner.Creature, null);
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, statGain, Owner.Creature, null);
    }

    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        if (player != Owner || player.PlayerCombatState?.TurnNumber != 1) return count;
        return count + DynamicVars["ExtraDraw"].BaseValue;
    }

    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        if (player != Owner || player.PlayerCombatState?.TurnNumber != 1) return amount;
        return amount + DynamicVars["ExtraEnergy"].BaseValue;
    }
}
