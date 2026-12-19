using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using PerfectCurse.Relics.Cursed;

namespace PerfectCurse.Powers;

public abstract class CursedTemporaryDexterityPower<TRelic> : TemporaryDexterityPower
    where TRelic : RelicModel
{
    public override AbstractModel OriginModel => ModelDb.Relic<TRelic>();
    protected override bool IsPositive => false;
}

public sealed class CursedAnchorDexterityPower : CursedTemporaryDexterityPower<CursedAnchor>;
public sealed class CursedSplintDexterityPower : CursedTemporaryDexterityPower<CursedSplint>;
public sealed class CursedHelmDexterityPower : CursedTemporaryDexterityPower<CursedHelm>;
