using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(EventRelicPool))]
public sealed class CursedStar : CursedRelic<BlackStar>
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (player != Owner || room?.RoomType != RoomType.Elite) return false;

        var removed = rewards.RemoveAll(reward => reward is CardReward or RelicReward);
        if (removed > 0) Flash();
        return removed > 0;
    }
}
