using System.Drawing;

namespace POECraftMaster.Crafting;

public static class AffixMatcher
{
    public static string[] Rules(string? text) => (text ?? "").Split(['\r', '\n'],
        StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Distinct(StringComparer.Ordinal).ToArray();

    // Retain the old full-word behavior as an ordinal substring match, fixing its overrun bug.
    public static int Count(string text, string[] rules) => rules.Count(rule =>
        text.Contains(rule, StringComparison.Ordinal));

    public static bool Sparse(string text, string search)
    {
        int index = 0;
        foreach (char character in text)
            if (index < search.Length && character == search[index]) index++;
        return index == search.Length;
    }
}
