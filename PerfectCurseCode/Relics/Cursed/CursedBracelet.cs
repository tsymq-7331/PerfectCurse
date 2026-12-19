using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class CursedBracelet : CursedRelic<JuzuBracelet>
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override IReadOnlySet<RoomType> ModifyUnknownMapPointRoomTypes(IReadOnlySet<RoomType> roomTypes)
    {
        var filtered = new HashSet<RoomType>(roomTypes);
        filtered.Remove(RoomType.Treasure);
        filtered.Remove(RoomType.Shop);
        return filtered;
    }
}
