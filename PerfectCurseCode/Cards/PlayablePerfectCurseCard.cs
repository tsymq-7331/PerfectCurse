using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using PerfectCurse.Extensions;

namespace PerfectCurse.Cards;

public abstract class PlayablePerfectCurseCard(int cost, TargetType target)
    : CustomCardModel(cost, CardType.Curse, CardRarity.Curse, target)
{
    public override int MaxUpgradeLevel => 0;
    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardPortrait();
    public override string CustomPortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardPortrait(big: true);
}
