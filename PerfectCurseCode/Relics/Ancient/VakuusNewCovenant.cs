using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using PerfectCurse.Cards.Curses;

namespace PerfectCurse.Relics.Ancient;

[Pool(typeof(EventRelicPool))]
public sealed class VakuusNewCovenant : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ReplayGain", 1m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromCardWithCardHoverTips<Murmur>();

    public override async Task AfterObtained()
    {
        Flash();
        await CardPileCmd.AddCurseToDeck<Murmur>(Owner);
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner) return Task.CompletedTask;

        var candidates = PileType.Hand.GetPile(Owner).Cards
            .Where(card => card.Type != CardType.Curse)
            .ToList();

        if (candidates.Count == 0) return Task.CompletedTask;

        var chosen = Owner.RunState.Rng.CombatCardSelection.NextItem(candidates);
        if (chosen is null) return Task.CompletedTask;

        Flash();
        chosen.BaseReplayCount += DynamicVars["ReplayGain"].IntValue;
        return Task.CompletedTask;
    }
}
