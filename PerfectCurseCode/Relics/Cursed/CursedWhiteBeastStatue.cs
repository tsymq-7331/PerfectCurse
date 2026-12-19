using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class CursedWhiteBeastStatue : CursedRelic<WhiteBeastStatue>
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (player != Owner || room is not CombatRoom) return false;
        var removed = rewards.RemoveAll(reward => reward is PotionReward);
        if (removed > 0) Flash();
        return removed > 0;
    }
}
