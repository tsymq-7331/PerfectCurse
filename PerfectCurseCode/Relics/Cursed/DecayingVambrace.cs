using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class DecayingVambrace : CursedRelic<Vambrace>
{
    private CardModel? _triggeringCard;
    private bool _blockCardConsumed;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override Task BeforeCombatStart()
    {
        _triggeringCard = null;
        _blockCardConsumed = false;
        return Task.CompletedTask;
    }

    public override decimal ModifyBlockMultiplicative(
        Creature target,
        decimal amount,
        ValueProp props,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (!props.IsCardOrMonsterMove() || cardSource is null) return 1m;
        if (_triggeringCard is not null && _triggeringCard != cardSource) return 1m;
        if (cardSource.Owner != Owner || _blockCardConsumed) return 1m;
        return 0.5m;
    }

    public override Task AfterModifyingBlockAmount(decimal amount, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (amount <= 0m || cardSource is null || cardSource.Owner != Owner || _blockCardConsumed)
            return Task.CompletedTask;

        _triggeringCard = cardSource;
        Flash();
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner == Owner && cardPlay.Card == _triggeringCard)
        {
            _blockCardConsumed = true;
            _triggeringCard = null;
        }

        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _triggeringCard = null;
        _blockCardConsumed = false;
        return Task.CompletedTask;
    }
}
