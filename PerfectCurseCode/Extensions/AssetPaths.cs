using Godot;

namespace PerfectCurse.Extensions;

public static class AssetPaths
{
    public static string CardPortrait(this string file, bool big = false) =>
        ResolveAsset(big ? "images/card_portraits/big" : "images/card_portraits", file, "card.png");

    public static string RelicIcon(this string file, bool big = false) =>
        ResolveAsset(big ? "images/relics/big" : "images/relics", file, "relic.png");

    public static string RelicOutline(this string file) =>
        ResolveAsset("images/relics/outline", file, "../relic_outline.png");

    public static string? PotionIcon(this string file, string? fallback)
    {
        var direct = $"{MainFile.ResPath}/images/potions/{file}";
        if (ResourceLoader.Exists(direct)) return direct;

        var compact = $"{MainFile.ResPath}/images/potions/{file.Replace("_", "")}";
        return ResourceLoader.Exists(compact) ? compact : fallback;
    }

    public static string PowerIcon(this string file, bool big = false) =>
        ResolveAsset(big ? "images/powers/big" : "images/powers", file, "power.png");

    private static string ResolveAsset(string subDir, string file, string fallbackFile)
    {
        var direct = $"{MainFile.ResPath}/{subDir}/{file}";
        if (ResourceLoader.Exists(direct)) return direct;

        var compactFile = file.Replace("_", "");
        if (compactFile != file)
        {
            var compact = $"{MainFile.ResPath}/{subDir}/{compactFile}";
            if (ResourceLoader.Exists(compact)) return compact;
        }

        return fallbackFile.StartsWith("../", StringComparison.Ordinal)
            ? $"{MainFile.ResPath}/images/relics/relic_outline.png"
            : $"{MainFile.ResPath}/{subDir}/{fallbackFile}";
    }
}
