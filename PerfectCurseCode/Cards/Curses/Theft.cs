using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace PerfectCurse.Cards.Curses;

[Pool(typeof(CurseCardPool))]
public sealed class Theft : PerfectCurseCard, IImmediateCurseEffect
{
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Pile?.Type != PileType.Hand || cardPlay.Card == this || cardPlay.Card.Owner != Owner) return;
        await PlayerCmd.LoseGold(1m, Owner, GoldLossType.Lost);
    }

    public Task TriggerImmediateCurseEffect(PlayerChoiceContext choiceContext) => Task.CompletedTask;
}
