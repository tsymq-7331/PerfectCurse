using MegaCrit.Sts2.Core.Entities.Cards;

namespace PerfectCurse.Cards.Curses;

[Pool(typeof(CurseCardPool))]
public sealed class Prejudice : PerfectCurseCard, ICardTypeRestriction
{
    public CardType BlockedCardType => CardType.Skill;
}
