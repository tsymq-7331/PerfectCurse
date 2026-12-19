using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class BloodstainedRazorTooth : CursedRelic<RazorTooth>
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner || !cardPlay.Card.IsUpgraded)
            return Task.CompletedTask;

        Flash();
        CardCmd.RemoveAllUpgrades(cardPlay.Card);
        return Task.CompletedTask;
    }
}
