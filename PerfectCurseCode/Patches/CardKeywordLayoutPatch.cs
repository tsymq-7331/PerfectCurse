using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace PerfectCurse.Patches;

// 将本 Mod 卡牌顶部/底部连续的关键词词条合并到同一行，避免多词条各占一行压缩正文说明字号
[HarmonyPatch]
public static class CardKeywordLayoutPatch
{
    private static readonly Func<CardKeyword, string>? GetKeywordCardText =
        typeof(CardKeyword).Assembly.GetType("MegaCrit.Sts2.Core.Entities.Cards.CardKeywordExtensions") is { } extType
        && AccessTools.Method(extType, "GetCardText", [typeof(CardKeyword)]) is { } m
            ? m.CreateDelegate<Func<CardKeyword, string>>()
            : null;

    [HarmonyTargetMethod]
    private static MethodBase TargetMethod() =>
        typeof(CardModel)
            .GetMethods(BindingFlags.Instance | BindingFlags.NonPublic)
            .Single(m => m.Name == nameof(CardModel.GetDescriptionForPile) && m.GetParameters().Length == 3);

    [HarmonyPostfix]
    private static void Postfix(CardModel __instance, ref string __result)
    {
        if (string.IsNullOrEmpty(__result) || GetKeywordCardText is null)
            return;

        if (__instance.GetType().Namespace?.StartsWith("PerfectCurse", StringComparison.Ordinal) != true)
            return;

        var lines = __result.Split('\n');
        if (lines.Length < 2)
            return;

        var keywordTexts = new HashSet<string>(StringComparer.Ordinal);
        foreach (var kw in __instance.Keywords)
            keywordTexts.Add(GetKeywordCardText(kw));
        keywordTexts.Add(GetKeywordCardText(CardKeyword.Retain));
        keywordTexts.Add(GetKeywordCardText(CardKeyword.Exhaust));

        var prefixCount = 0;
        while (prefixCount < lines.Length && keywordTexts.Contains(lines[prefixCount]))
            prefixCount++;

        var suffixCount = 0;
        while (suffixCount < lines.Length - prefixCount
               && keywordTexts.Contains(lines[lines.Length - 1 - suffixCount]))
            suffixCount++;

        if (prefixCount < 2 && suffixCount < 2)
            return;

        var merged = new List<string>(lines.Length);

        if (prefixCount >= 2)
            merged.Add(JoinKeywords(lines, 0, prefixCount));
        else
            for (var i = 0; i < prefixCount; i++)
                merged.Add(lines[i]);

        var bodyEnd = lines.Length - suffixCount;
        for (var i = prefixCount; i < bodyEnd; i++)
            merged.Add(lines[i]);

        if (suffixCount >= 2)
            merged.Add(JoinKeywords(lines, bodyEnd, suffixCount));
        else
            for (var i = bodyEnd; i < lines.Length; i++)
                merged.Add(lines[i]);

        __result = string.Join('\n', merged);
    }

    private static string JoinKeywords(string[] lines, int start, int count)
    {
        var first = lines[start];
        var separator = first.EndsWith('。') || first.EndsWith("。[/gold]", StringComparison.Ordinal)
            ? string.Empty
            : " ";
        return string.Join(separator, lines, start, count);
    }
}
