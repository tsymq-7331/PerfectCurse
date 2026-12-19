using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace PerfectCurse.Relics.Standard;

[Pool(typeof(SharedRelicPool))]
public sealed class ChromaticSketch : PerfectCurseRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;
    public override int MerchantCost => (int)Math.Round(base.MerchantCost * 1.5m);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("RelicCount", 3m)];

    public override async Task AfterObtained()
    {
        await base.AfterObtained();

        RelicPoolModel[] characterPools =
        [
            ModelDb.RelicPool<IroncladRelicPool>(),
            ModelDb.RelicPool<SilentRelicPool>(),
            ModelDb.RelicPool<RegentRelicPool>(),
            ModelDb.RelicPool<NecrobinderRelicPool>(),
            ModelDb.RelicPool<DefectRelicPool>()
        ];

        var ownedIds = Owner.Relics.Select(relic => relic.Id).ToHashSet();
        var candidates = characterPools
            .Where(pool => pool.Id != Owner.Character.RelicPool.Id)
            .SelectMany(pool => pool.AllRelics)
            .Where(relic => !ownedIds.Contains(relic.Id)
                && relic.Rarity is RelicRarity.Common or RelicRarity.Uncommon or RelicRarity.Rare or RelicRarity.Shop)
            .GroupBy(relic => relic.Id)
            .Select(group => group.First())
            .ToList();

        var count = Math.Min(DynamicVars["RelicCount"].IntValue, candidates.Count);
        if (count <= 0) return;

        Flash();
        var rng = Owner.RunState.Rng.UpFront;
        for (var i = 0; i < count; i++)
        {
            var chosen = rng.NextItem(candidates);
            if (chosen is null) break;

            candidates.Remove(chosen);
            await RelicCmd.Obtain(chosen.ToMutable(), Owner);
        }
    }
}
