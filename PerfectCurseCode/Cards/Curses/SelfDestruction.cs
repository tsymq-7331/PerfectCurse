using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace PerfectCurse.Cards.Curses;

[Pool(typeof(CurseCardPool))]
public sealed class SelfDestruction : PlayablePerfectCurseCard, IPriorityCurse
{
    public SelfDestruction() : base(0, TargetType.Self) { }

    protected override bool HasEnergyCostX => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Eternal, CardKeyword.Retain, CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var x = cardPlay.Resources.EnergySpent;
        if (x <= 0) return;

        await PlayerCmd.GainEnergy(x, Owner);
        await CreatureCmd.LoseMaxHp(choiceContext, Owner.Creature, x, this);
    }
}
