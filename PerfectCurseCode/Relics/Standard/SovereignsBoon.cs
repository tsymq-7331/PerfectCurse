using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(RegentRelicPool))]
public sealed class SovereignsBoon : PerfectCurseRelic
{
    private static int _mirrorDepth;

    public override RelicRarity Rarity => RelicRarity.Shop;

    public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (creator != Owner || _mirrorDepth > 0) return;
        var combatState = Owner.Creature.CombatState;
        if (combatState is null) return;

        var teammates = combatState.Players
            .Where(player => player != Owner && player.Creature.IsAlive)
            .ToList();

        if (teammates.Count == 0) return;

        _mirrorDepth++;
        try
        {
            Flash();
            foreach (var teammate in teammates)
            {
                var copy = combatState.CreateCard(card.CanonicalInstance, teammate);
                for (var i = 0; i < card.CurrentUpgradeLevel; i++)
                    CardCmd.Upgrade(copy);

                await CardPileCmd.AddGeneratedCardToCombat(
                    copy, PileType.Hand, teammate, CardPilePosition.Bottom);
            }
        }
        finally
        {
            _mirrorDepth--;
        }
    }
}
