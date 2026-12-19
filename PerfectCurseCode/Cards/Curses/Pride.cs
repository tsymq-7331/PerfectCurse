using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Powers;
using PerfectCurse.Powers;

namespace PerfectCurse.Cards.Curses;

[Pool(typeof(CurseCardPool))]
public sealed class Pride : PerfectCurseCard, IImmediateCurseEffect
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        base.CanonicalKeywords.Concat([CardKeyword.Eternal]);

    public override bool HasTurnEndInHandEffect => true;

    public override void AfterCreated()
    {
        base.AfterCreated();
        if (IsMutable && Enchantment is null)
            EnchantInternal(ModelDb.Enchantment<PerfectFit>().ToMutable(), 1m);
    }

    public override async Task BeforeCombatStartLate()
    {
        if (Pile?.Type == PileType.Draw)
            await CardPileCmd.Add(this, PileType.Discard, CardPilePosition.Bottom, this, false);
    }

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        var handCount = PileType.Hand.GetPile(Owner).Cards.Count;
        if (handCount <= 0) return;

        var owner = Owner.Creature;
        await PowerCmd.Apply<StrengthPower>(choiceContext, owner, -handCount, owner, this);
        await PowerCmd.Apply<DexterityPower>(choiceContext, owner, -handCount, owner, this);
    }

    public Task TriggerImmediateCurseEffect(PlayerChoiceContext choiceContext) => OnTurnEndInHand(choiceContext);

    public override async Task AfterCardChangedPiles(
        CardModel card,
        PileType oldPileType,
        AbstractModel? clonedBy)
    {
        if (card != this || Pile?.Type != PileType.Exhaust || Owner?.Creature is not { IsAlive: true } owner)
            return;

        var applied = await PowerCmd.Apply<PrideReturnPower>(
            new HookPlayerChoiceContext(this, Owner, Owner.NetId, GameActionType.Combat),
            owner,
            1m,
            owner,
            this);
        var power = applied ?? owner.GetPower<PrideReturnPower>();
        power?.TrackExhaustedCard(this);
    }
}
