using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(NecrobinderRelicPool))]
public sealed class SacrificeScroll : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ExtraPercent", 50m)];

    public override Creature ModifyUnblockedDamageTarget(
        Creature target,
        decimal amount,
        ValueProp props,
        Creature? dealer)
    {
        if (target == Owner.Creature && Owner.IsOstyAlive && Owner.Osty is not null)
            return Owner.Osty;

        return target;
    }

    public override decimal ModifyHpLostBeforeOsty(
        Creature target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        DamagePreviewTiming timing)
    {
        if (target != Owner.Creature || amount <= 0m || props.IsPoweredAttack())
            return amount;

        return Math.Ceiling(amount * (1m + DynamicVars["ExtraPercent"].BaseValue / 100m));
    }
}
