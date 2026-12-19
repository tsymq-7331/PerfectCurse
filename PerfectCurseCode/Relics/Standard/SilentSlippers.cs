using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(SilentRelicPool))]
public sealed class SilentSlippers : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner) return Task.CompletedTask;

        var candidates = PileType.Hand.GetPile(Owner).Cards
            .Where(card => !card.Keywords.Contains(CardKeyword.Sly))
            .ToList();

        if (candidates.Count == 0) return Task.CompletedTask;

        var chosen = Owner.RunState.Rng.CombatCardSelection.NextItem(candidates);
        if (chosen is null) return Task.CompletedTask;

        Flash();
        CardCmd.ApplyKeyword(chosen, CardKeyword.Sly);
        return Task.CompletedTask;
    }
}
