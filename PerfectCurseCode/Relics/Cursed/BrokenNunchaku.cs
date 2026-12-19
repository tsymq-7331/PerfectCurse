using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class BrokenNunchaku : CursedRelic<Nunchaku>
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    public override bool ShowCounter => true;
    public override int DisplayAmount => AttacksPlayed % DynamicVars["Cards"].IntValue;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Cards", 5m),
        new DynamicVar("EnergyLoss", 1m)
    ];

    [SavedProperty]
    public int AttacksPlayed { get; private set; }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner || cardPlay.Card.Type != CardType.Attack) return;

        AttacksPlayed++;
        InvokeDisplayAmountChanged();
        if (AttacksPlayed % DynamicVars["Cards"].IntValue != 0) return;

        Flash([Owner.Creature]);
        await PlayerCmd.LoseEnergy(DynamicVars["EnergyLoss"].BaseValue, Owner);
    }
}
