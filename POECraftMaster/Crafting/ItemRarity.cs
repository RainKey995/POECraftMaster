using System.Drawing;

namespace POECraftMaster.Crafting;

public static class ItemRarity
{
    public static bool IsMagic(string text)
    {
        foreach (string line in text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            string header = string.Concat(line.Where(character => !char.IsWhiteSpace(character)))
                .Replace('：', ':');
            int separator = header.IndexOf(':');
            if (separator < 0) continue;
            string name = header[..separator];
            if (name != "稀有度" && !name.Equals("Rarity", StringComparison.OrdinalIgnoreCase)) continue;
            string value = header[(separator + 1)..];
            return value == "魔法" || value.Equals("Magic", StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }
}
