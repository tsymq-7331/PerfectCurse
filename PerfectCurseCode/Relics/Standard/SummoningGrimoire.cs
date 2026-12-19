using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(NecrobinderRelicPool))]
public sealed class SummoningGrimoire : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("MaxHpLoss", 3m),
        new SummonVar(10m)
    ];

    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext,
        Creature creature,
        CardModel? source,
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (wasRemovalPrevented
            || !creature.IsPet
            || creature.PetOwner != Owner
            || creature.Monster is not Osty
            || !Owner.Creature.IsAlive)
        {
            return;
        }

        Flash();
        var newMaxHp = Math.Max(1m, Owner.Creature.MaxHp - DynamicVars["MaxHpLoss"].BaseValue);
        await CreatureCmd.SetMaxHp(Owner.Creature, newMaxHp);
        await OstyCmd.Summon(choiceContext, Owner, DynamicVars.Summon.BaseValue, this);
    }
}
