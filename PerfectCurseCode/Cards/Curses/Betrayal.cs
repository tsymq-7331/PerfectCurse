using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using PerfectCurse.Powers;

namespace PerfectCurse.Cards.Curses;

[Pool(typeof(CurseCardPool))]
public sealed class Betrayal : PerfectCurseCard, IImmediateCurseEffect
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        base.CanonicalKeywords.Concat([CardKeyword.Eternal, CardKeyword.Innate]);

    public override bool HasTurnEndInHandEffect => true;

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        var owner = Owner.Creature;
        await PowerCmd.Apply<VulnerablePower>(choiceContext, owner, 3m, owner, this);
        await PowerCmd.Apply<WeakPower>(choiceContext, owner, 3m, owner, this);
        await PowerCmd.Apply<ShrinkPower>(choiceContext, owner, 3m, owner, this);
        await PowerCmd.Apply<FrailPower>(choiceContext, owner, 3m, owner, this);
        await PowerCmd.Apply<StrengthPower>(choiceContext, owner, -3m, owner, this);
        await PowerCmd.Apply<DexterityPower>(choiceContext, owner, -3m, owner, this);
        await PowerCmd.Apply<BetrayalPower>(choiceContext, owner, 3m, owner, this);
    }

    public Task TriggerImmediateCurseEffect(PlayerChoiceContext choiceContext) => OnTurnEndInHand(choiceContext);
}
