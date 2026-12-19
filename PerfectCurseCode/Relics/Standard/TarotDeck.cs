using System.Reflection;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(SharedRelicPool))]
public sealed class TarotDeck : PerfectCurseRelic
{
    private static readonly FieldInfo? ActRoomsField = AccessTools.Field(typeof(ActModel), "_rooms");
    private static readonly FieldInfo? GrabBagDequesField = AccessTools.Field(typeof(RelicGrabBag), "_deques");

    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            if (Owner?.RunState is null) yield break;

            var runState = Owner.RunState;
            var rooms = ActRoomsField?.GetValue(runState.Act) as RoomSet;
            var unknownText = new LocString("relics", "PERFECTCURSE-TAROT_DECK.unknown").GetFormattedText();

            var nextMonster = rooms?.NextNormalEncounter?.Title.GetFormattedText() ?? unknownText;
            var nextEvent = rooms?.NextEvent?.Title.GetFormattedText() ?? unknownText;
            var nextTreasureRelic = PeekNextRelicTitle(RelicRarity.Common) ?? unknownText;
            var nextShopRelic = PeekNextRelicTitle(RelicRarity.Shop) ?? unknownText;

            var title = new LocString("relics", "PERFECTCURSE-TAROT_DECK.previewTitle");
            var body = new LocString("relics", "PERFECTCURSE-TAROT_DECK.previewBody");
            body.Add("Monster", nextMonster);
            body.Add("Event", nextEvent);
            body.Add("Treasure", nextTreasureRelic);
            body.Add("Shop", nextShopRelic);

            yield return new HoverTip(title, body, null);
        }
    }

    private string? PeekNextRelicTitle(RelicRarity rarity) =>
        PeekDequeHead(Owner.RelicGrabBag, rarity) ?? PeekDequeHead(Owner.RunState.SharedRelicGrabBag, rarity);

    private static string? PeekDequeHead(RelicGrabBag bag, RelicRarity rarity)
    {
        if (GrabBagDequesField?.GetValue(bag) is Dictionary<RelicRarity, List<RelicModel>> deques
            && deques.TryGetValue(rarity, out var list)
            && list.Count > 0)
        {
            return list[0].Title.GetFormattedText();
        }

        return null;
    }
}
