using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using PerfectCurse.Powers;

namespace PerfectCurse.Cards.Curses;

[Pool(typeof(CurseCardPool))]
public sealed class Assimilation : PerfectCurseCard, IImmediateCurseEffect
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        base.CanonicalKeywords.Concat([CardKeyword.Eternal]);

    public override bool HasTurnEndInHandEffect => true;

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        var combatState = CombatState ?? throw new InvalidOperationException("Assimilation requires an active combat.");

        // 施加到自身：可被玩家自身人工制品阻止；若被阻止，玩家受伤不会同步给敌方，但敌方受伤仍会同步给玩家
        await PowerCmd.Apply<AssimilationPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

        // 施加到所有存活敌方：可被敌方人工制品阻止；联机时仅关联当前触发同化的玩家，不向未同化队友传导
        foreach (var enemy in combatState.HittableEnemies.ToList())
        {
            var applied = await PowerCmd.Apply<AssimilationPower>(choiceContext, enemy, 1m, Owner.Creature, this);
            var enemyPower = applied ?? enemy.GetPower<AssimilationPower>();
            enemyPower?.LinkPlayer(Owner);
        }
    }

    public Task TriggerImmediateCurseEffect(PlayerChoiceContext choiceContext) => OnTurnEndInHand(choiceContext);
}
