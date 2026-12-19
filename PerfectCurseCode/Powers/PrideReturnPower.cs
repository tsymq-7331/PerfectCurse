using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace PerfectCurse.Powers;

public sealed class PrideReturnPower : PerfectCursePower
{
    private readonly List<PendingPrideCard> _pending = [];

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public void TrackExhaustedCard(CardModel card)
    {
        if (_pending.Any(entry => ReferenceEquals(entry.Card, card))) return;
        _pending.Add(new PendingPrideCard(card));
        SetAmount(_pending.Count, silent: true);
    }

    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> creatures,
        ICombatState combatState)
    {
        if (side == Owner.Side)
        {
            foreach (var entry in _pending)
                entry.ReadyToReturn = true;
        }

        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> creatures)
    {
        if (side != Owner.Side || _pending.Count == 0) return;

        var ready = _pending.Where(entry => entry.ReadyToReturn).ToList();
        if (ready.Count == 0) return;

        Flash();
        foreach (var entry in ready)
        {
            _pending.Remove(entry);
            if (entry.Card.Pile?.Type == PileType.Exhaust)
                await CardPileCmd.Add(entry.Card, PileType.Discard, CardPilePosition.Bottom, this, false);
        }

        if (_pending.Count == 0)
            await PowerCmd.Remove(this);
        else
            SetAmount(_pending.Count, silent: true);
    }

    private sealed class PendingPrideCard(CardModel card)
    {
        public CardModel Card { get; } = card;
        public bool ReadyToReturn { get; set; }
    }
}
