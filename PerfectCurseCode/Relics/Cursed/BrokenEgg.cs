using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class BrokenEgg : CursedRelic<MoltenEgg>
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override decimal ModifyCardRewardUpgradeOdds(Player player, CardModel card, decimal odds) =>
        player == Owner ? 0m : odds;

    public override bool TryModifyCardRewardOptionsLate(
        Player player,
        List<CardCreationResult> cardRewards,
        CardCreationOptions options)
    {
        if (player != Owner) return false;
        return StripUpgrades(cardRewards);
    }

    public override void ModifyMerchantCardCreationResults(Player player, List<CardCreationResult> cards)
    {
        if (player != Owner) return;
        StripUpgrades(cards);
    }

    public override bool TryModifyCardBeingAddedToDeck(CardModel card, out CardModel? newCard)
    {
        newCard = null;
        if (card.Owner != Owner || !card.IsUpgraded) return false;

        var clone = Owner.RunState.CloneCard(card);
        CardCmd.RemoveAllUpgrades(clone);
        Flash();
        newCard = clone;
        return true;
    }

    private bool StripUpgrades(List<CardCreationResult> results)
    {
        var modified = false;
        foreach (var result in results)
        {
            if (!result.Card.IsUpgraded) continue;
            CardCmd.RemoveAllUpgrades(result.Card);
            modified = true;
        }

        if (modified) Flash();
        return modified;
    }
}
