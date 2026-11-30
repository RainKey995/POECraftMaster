namespace POECraftMaster.Crafting;

public static class ItemProperty
{
    public static bool IsRarity(ItemRarity rarity, string itemText)
    {
        string expectedValue = rarity switch
        {
            ItemRarity.Normal => "普通",
            ItemRarity.Magic => "魔法",
            ItemRarity.Rare => "稀有",
            ItemRarity.Unique => "传奇",
            _ => string.Empty
        };
        if (expectedValue.Length == 0) return false;

        foreach (string line in itemText.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            string header = string.Concat(line.Where(character => !char.IsWhiteSpace(character)))
                .Replace('：', ':');
            int separator = header.IndexOf(':');
            if (separator < 0) continue;
            string name = header[..separator];
            if (name != "稀有度" && !name.Equals("Rarity", StringComparison.OrdinalIgnoreCase)) continue;
            string value = header[(separator + 1)..];
            return value == expectedValue || value.Equals(rarity.ToString(), StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }
}
