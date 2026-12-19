using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using PerfectCurse.Events;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(SharedRelicPool))]
public sealed class ArenaDuelScroll : PerfectCurseRelic
{
    [SavedProperty]
    public bool IsConsumed { get; private set; }

    public override RelicRarity Rarity => RelicRarity.Shop;

    public void MarkConsumed()
    {
        if (IsConsumed) return;
        IsConsumed = true;
        Flash();
    }

    public override IReadOnlySet<RoomType> ModifyUnknownMapPointRoomTypes(IReadOnlySet<RoomType> roomTypes)
    {
        if (IsConsumed) return roomTypes;
        return new HashSet<RoomType> { RoomType.Event };
    }

    public override EventModel ModifyNextEvent(EventModel currentEvent)
    {
        if (IsConsumed) return currentEvent;
        return ModelDb.Event<ColosseumArena>().ToMutable();
    }
}
