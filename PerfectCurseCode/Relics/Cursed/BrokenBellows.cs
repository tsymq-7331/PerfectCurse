using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class BrokenBellows : CursedRelic<Bellows>
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || player.PlayerCombatState?.TurnNumber != 1)
            return Task.CompletedTask;

        var upgraded = PileType.Hand.GetPile(Owner).Cards
            .Where(card => card.IsUpgraded)
            .ToList();

        if (upgraded.Count == 0) return Task.CompletedTask;

        Flash();
        foreach (var card in upgraded)
            CardCmd.RemoveAllUpgrades(card);

        return Task.CompletedTask;
    }
}
