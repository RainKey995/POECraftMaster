namespace POECraftMaster.Crafting;

public static class ItemProperty
{
    public static bool IsRarity(ItemRarity rarity, string itemText)
    {
        return rarity != ItemRarity.Unknow && GetRarity(itemText) == rarity;
    }

    public static ItemRarity GetRarity(string itemText)
    {
        foreach (string line in itemText.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            string header = string.Concat(line.Where(character => !char.IsWhiteSpace(character)))
                .Replace('：', ':');
            int separator = header.IndexOf(':');
            if (separator < 0) continue;
            string name = header[..separator];
            if (name != "稀有度" && !name.Equals("Rarity", StringComparison.OrdinalIgnoreCase)) continue;
            string value = header[(separator + 1)..];
            return value.ToLowerInvariant() switch
            {
                "普通" or "normal" => ItemRarity.Normal,
                "魔法" or "magic" => ItemRarity.Magic,
                "稀有" or "rare" => ItemRarity.Rare,
                "传奇" or "unique" => ItemRarity.Unique,
                _ => ItemRarity.Unknow
            };
        }
        return ItemRarity.Unknow;
    }
}
