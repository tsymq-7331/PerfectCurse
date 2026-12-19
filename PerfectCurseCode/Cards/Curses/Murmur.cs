using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using PerfectCurse.Powers;

namespace PerfectCurse.Cards.Curses;

[Pool(typeof(CurseCardPool))]
public sealed class Murmur : PerfectCurseCard, IImmediateCurseEffect
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        base.CanonicalKeywords.Concat([CardKeyword.Eternal, CardKeyword.Innate]);

    public override bool HasTurnEndInHandEffect => true;

    public override void AfterCreated()
    {
        base.AfterCreated();
        if (IsMutable && Enchantment is null)
            EnchantInternal(ModelDb.Enchantment<PerfectFit>().ToMutable(), 1m);
    }

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext) =>
        await PowerCmd.Apply<MurmurPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

    public Task TriggerImmediateCurseEffect(PlayerChoiceContext choiceContext) => OnTurnEndInHand(choiceContext);
}
