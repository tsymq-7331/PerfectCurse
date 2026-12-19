using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace PerfectCurse.Relics.Cursed;

public interface ICursedRelic
{
    bool IsRevealed { get; }
    LocString DisguiseDescription { get; }
    LocString DisguiseEventDescription { get; }
    LocString DisguiseDynamicDescription { get; }
    LocString DisguiseDynamicEventDescription { get; }
    LocString DisguiseFlavor { get; }
    HoverTip DisguiseHoverTip { get; }
    IEnumerable<IHoverTip> DisguiseHoverTips { get; }
}

public abstract class CursedRelic<TDisguise> : PerfectCurseRelic, ICursedRelic
    where TDisguise : RelicModel, new()
{
    [SavedProperty]
    public bool IsRevealed { get; protected set; }

    private static TDisguise Disguise => ModelDb.Relic<TDisguise>();
    public LocString DisguiseDescription => new("relics", $"{Disguise.Id.Entry}.description");
    public LocString DisguiseEventDescription => new("relics", $"{Disguise.Id.Entry}.eventDescription");
    public LocString DisguiseDynamicDescription => Disguise.DynamicDescription;
    public LocString DisguiseDynamicEventDescription => Disguise.DynamicEventDescription;
    public LocString DisguiseFlavor => Disguise.Flavor;
    public HoverTip DisguiseHoverTip => Disguise.HoverTip;
    public IEnumerable<IHoverTip> DisguiseHoverTips => Disguise.HoverTips;

    public override bool HasUponPickupEffect => true;
    public override LocString Title => IsRevealed ? base.Title : Disguise.Title;
    public override string PackedIconPath => IsRevealed ? base.PackedIconPath : Disguise.PackedIconPath;
    protected override string PackedIconOutlinePath => IsRevealed
        ? base.PackedIconOutlinePath
        : $"res://images/atlases/relic_outline_atlas.sprites/{Disguise.Id.Entry.ToLowerInvariant()}.tres";
    protected override string BigIconPath => IsRevealed
        ? base.BigIconPath
        : $"res://images/relics/{Disguise.Id.Entry.ToLowerInvariant()}.png";

    public override async Task AfterObtained()
    {
        await base.AfterObtained();
        IsRevealed = true;
        RelicIconChanged();
        InvokeDisplayAmountChanged();
        Flash();
    }
}
