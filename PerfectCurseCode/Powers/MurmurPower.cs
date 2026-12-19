using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;

namespace PerfectCurse.Powers;

public sealed class MurmurPower : PerfectCursePower
{
    private const int MaxCardsToPlay = 13;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterAutoPrePlayPhaseEnteredLate(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player != Owner.Player) return;
        var combatState = player.Creature.CombatState;
        var playerCombatState = player.PlayerCombatState;
        if (combatState is null || playerCombatState is null) return;

        Flash();

        var startTurn = playerCombatState.TurnNumber;
        var cardsPlayed = 0;

        using (RunManager.Instance.CardSelectorStack.PushSelector(player, new VakuuCardSelector()))
        {
            while (cardsPlayed < MaxCardsToPlay
                && !CombatManager.Instance.IsOverOrEnding
                && !CombatManager.Instance.IsPlayerReadyToEndTurn(player)
                && playerCombatState.TurnNumber == startTurn)
            {
                var card = PileType.Hand.GetPile(player).Cards.FirstOrDefault(c => c.CanPlay());
                if (card is null) break;

                var target = GetTarget(player, card, combatState);
                await card.SpendResources();
                await CardCmd.AutoPlay(choiceContext, card, target, AutoPlayType.Default, false, false);
                cardsPlayed++;
            }
        }

        await PowerCmd.Remove(this);
    }

    private static Creature? GetTarget(Player player, CardModel card, ICombatState combatState)
    {
        var rng = player.RunState.Rng.CombatTargets;
        return card.TargetType switch
        {
            TargetType.AnyEnemy => combatState.HittableEnemies.FirstOrDefault(),
            TargetType.AnyAlly => rng.NextItem(combatState.Allies.Where(c => c.IsAlive && c != player.Creature)),
            TargetType.AnyPlayer => player.Creature,
            _ => null
        };
    }
}
