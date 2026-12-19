using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.PotionPools;
using MegaCrit.Sts2.Core.Models.Potions;
using PerfectCurse.Extensions;

namespace PerfectCurse.Potions;

[Pool(typeof(EventPotionPool))]
public sealed class DeathOfTheSpire : CustomPotionModel
{
    public override PotionRarity Rarity => PotionRarity.Event;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;
    public override bool CanBeGeneratedInCombat => false;

    public override string? CustomPackedImagePath => "deathofthespire.png".PotionIcon(ModelDb.Potion<HeartOfIron>().ImagePath);
    public override string? CustomPackedOutlinePath => "deathofthespire_outline.png".PotionIcon(ModelDb.Potion<HeartOfIron>().OutlinePath);

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        await CreatureCmd.Heal(Owner.Creature, Owner.Creature.MaxHp);

        var combatState = Owner.Creature.CombatState;
        if (combatState is null) return;

        foreach (var enemy in combatState.HittableEnemies.ToList())
            await CreatureCmd.Stun(enemy);
    }
}
