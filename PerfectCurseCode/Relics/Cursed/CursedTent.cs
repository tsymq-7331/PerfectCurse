using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;

namespace PerfectCurse.Relics.Cursed;

[Pool(typeof(SharedRelicPool))]
public sealed class CursedTent : CursedRelic<MiniatureTent>
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        if (player != Owner || options.Count == 0) return false;

        options.Clear();
        Flash();
        return true;
    }

    public override bool ShouldDisableRemainingRestSiteOptions(Player player) =>
        player == Owner;
}
