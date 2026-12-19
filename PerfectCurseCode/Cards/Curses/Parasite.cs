using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Monsters;

namespace PerfectCurse.Cards.Curses;

[Pool(typeof(CurseCardPool))]
public sealed class Parasite : PerfectCurseCard, IImmediateCurseEffect
{
    public override bool HasTurnEndInHandEffect => true;

    protected override Task OnTurnEndInHand(PlayerChoiceContext choiceContext) => TriggerParasite();

    public Task TriggerImmediateCurseEffect(PlayerChoiceContext choiceContext) => TriggerParasite();

    private async Task TriggerParasite()
    {
        var combatState = CombatState ?? throw new InvalidOperationException("Parasite requires an active combat.");
        var infection = combatState.CreateCard<Infection>(Owner);
        await CardPileCmd.AddGeneratedCardToCombat(
            infection, PileType.Discard, Owner, CardPilePosition.Random);

        await TrySpawnWriggler(combatState);
    }

    private static async Task TrySpawnWriggler(ICombatState combatState)
    {
        string? slotName = null;
        if (combatState is CombatState concreteCombat && concreteCombat.Encounter is { Slots.Count: > 0 } encounter)
        {
            slotName = encounter.GetNextSlot(combatState);
            if (string.IsNullOrEmpty(slotName))
            {
                MainFile.Logger.Info("Parasite skipped spawning Wriggler because all enemy slots are occupied.");
                return;
            }
        }

        var wriggler = (Wriggler)ModelDb.Monster<Wriggler>().ToMutable();
        wriggler.StartStunned = false;
        await CreatureCmd.Add(wriggler, combatState, CombatSide.Enemy, slotName);
    }
}
