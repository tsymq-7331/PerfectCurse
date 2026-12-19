using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace PerfectCurse.Cards.Curses;

[Pool(typeof(CurseCardPool))]
public sealed class BurningAlive : PerfectCurseCard, IImmediateCurseEffect
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        base.CanonicalKeywords.Concat([CardKeyword.Retain]);

    public override async Task AfterCardDrawn(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        if (card != this) return;
        await AddUpgradedBurns();
    }

    public Task TriggerImmediateCurseEffect(PlayerChoiceContext choiceContext) => AddUpgradedBurns();

    private async Task AddUpgradedBurns()
    {
        var combatState = CombatState ?? throw new InvalidOperationException("Burning Alive requires an active combat.");

        for (var i = 0; i < 2; i++)
        {
            var burn = combatState.CreateCard<Burn>(Owner);
            CardCmd.Upgrade(burn);
            await CardPileCmd.AddGeneratedCardToCombat(
                burn, PileType.Draw, Owner, CardPilePosition.Random);
        }
    }
}
