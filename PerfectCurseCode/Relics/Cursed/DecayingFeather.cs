using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class DecayingFeather : CursedRelic<EternalFeather>
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Cards", 10m),
        new DynamicVar("HpLoss", 3m)
    ];

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room.RoomType != RoomType.RestSite) return;

        var groups = Owner.Deck.Cards.Count / DynamicVars["Cards"].IntValue;
        if (groups <= 0) return;

        Flash();
        var totalLoss = groups * DynamicVars["HpLoss"].BaseValue;
        await CreatureCmd.SetCurrentHp(Owner.Creature, Math.Max(1m, Owner.Creature.CurrentHp - totalLoss));
    }
}
