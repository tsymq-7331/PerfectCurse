using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace PerfectCurse.Cards.Curses;

[Pool(typeof(CurseCardPool))]
public sealed class Pestilence : PlayablePerfectCurseCard, IImmediateCurseEffect
{
    public Pestilence() : base(1, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Eternal, CardKeyword.Innate];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("MaxHpLoss", 4m)];

    public override bool HasTurnEndInHandEffect => true;

    protected override Task OnTurnEndInHand(PlayerChoiceContext choiceContext) =>
        CreatureCmd.LoseMaxHp(choiceContext, Owner.Creature, DynamicVars["MaxHpLoss"].BaseValue, this);

    public Task TriggerImmediateCurseEffect(PlayerChoiceContext choiceContext) =>
        OnTurnEndInHand(choiceContext);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = CombatState ?? throw new InvalidOperationException("Pestilence requires an active combat.");
        var teammates = combatState.Players
            .Where(player => player != Owner && player.Creature.IsAlive)
            .ToList();

        if (teammates.Count > 0)
        {
            ExhaustOnNextPlay = true;
            foreach (var teammate in teammates)
            {
                var copy = combatState.CreateCard<Pestilence>(teammate);
                await CardPileCmd.AddGeneratedCardToCombat(
                    copy, PileType.Discard, teammate, CardPilePosition.Random);
            }

            return;
        }

        ExhaustOnNextPlay = false;
        var selfCopy = combatState.CreateCard<Pestilence>(Owner);
        await CardPileCmd.AddGeneratedCardToCombat(
            selfCopy, PileType.Discard, Owner, CardPilePosition.Random);
    }
}
