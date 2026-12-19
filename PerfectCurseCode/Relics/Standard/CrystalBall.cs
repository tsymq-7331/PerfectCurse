using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rooms;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(SharedRelicPool))]
public sealed class CrystalBall : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            if (!IsMutable || Owner?.RunState is null) yield break;

            var predicted = PeekNextUnknownRoomType();
            var roomLabel = FormatRoomType(predicted);
            var title = new LocString("relics", "PERFECTCURSE-CRYSTAL_BALL.previewTitle");
            var body = new LocString("relics", "PERFECTCURSE-CRYSTAL_BALL.previewBody");
            body.Add("RoomType", roomLabel);
            yield return new HoverTip(title, body, null);
        }
    }

    private RoomType PeekNextUnknownRoomType()
    {
        var runState = Owner.RunState;
        var odds = runState.Odds.UnknownMapPoint;
        var peekRng = new Rng(runState.Rng.UnknownMapPoint.ToSerializable());
        var roll = peekRng.NextFloat();

        var threshold = odds.MonsterOdds;
        if (roll < threshold) return RoomType.Elite;

        threshold += odds.EliteOdds;
        if (roll < threshold) return RoomType.Elite;

        threshold += odds.TreasureOdds;
        if (roll < threshold) return RoomType.Treasure;

        threshold += odds.ShopOdds;
        if (roll < threshold) return RoomType.Shop;

        return RoomType.Event;
    }

    private static string FormatRoomType(RoomType roomType) => roomType switch
    {
        RoomType.Elite => new LocString("relics", "PERFECTCURSE-CRYSTAL_BALL.roomElite").GetFormattedText(),
        RoomType.Treasure => new LocString("relics", "PERFECTCURSE-CRYSTAL_BALL.roomTreasure").GetFormattedText(),
        RoomType.Shop => new LocString("relics", "PERFECTCURSE-CRYSTAL_BALL.roomShop").GetFormattedText(),
        _ => new LocString("relics", "PERFECTCURSE-CRYSTAL_BALL.roomEvent").GetFormattedText()
    };
}
