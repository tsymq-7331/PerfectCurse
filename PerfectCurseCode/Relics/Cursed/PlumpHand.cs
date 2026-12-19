using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class PlumpHand : CursedRelic<MummifiedHand>
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner || cardPlay.Card.Type != CardType.Power)
            return Task.CompletedTask;

        var candidates = PileType.Hand.GetPile(Owner).Cards
            .Where(card => card != cardPlay.Card
                && !card.EnergyCost.CostsX
                && card.EnergyCost.GetResolved() >= 0)
            .ToList();

        if (candidates.Count == 0) return Task.CompletedTask;

        var chosen = Owner.RunState.Rng.CombatCardSelection.NextItem(candidates);
        if (chosen is null) return Task.CompletedTask;

        Flash();
        chosen.EnergyCost.AddThisTurn(1);
        return Task.CompletedTask;
    }
}
