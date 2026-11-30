using POECraftMaster.Crafting;
using System.Reflection;

namespace POECraftMaster.Operations;

/// <summary>Explicit operations to expose to a future Lua runtime.</summary>
internal sealed class AtomicOperations(IGameAutomation game, CraftOptions options, CancellationToken token)
{
    public void Wait(int milliseconds)
    {
        CheckCancellation();
        if (milliseconds < 0)
            throw new ArgumentOutOfRangeException(nameof(milliseconds));
        game.Wait(milliseconds, token);
    }

    public void SelectCurrencyStash()
    {
        CheckCancellation();
        game.SelectCurrencyStash(token);
    }

    public string ReadItem(int slot)
    {
        CheckSlot(slot);
        return game.ReadItem(options.SlotPoint(slot), token);
    }

    public bool IsRarity(ItemRarity rarity, string itemText)
    {
        CheckCancellation();
        return ItemProperty.IsRarity(rarity, itemText);
    }

    public ItemRarity GetRarity(string itemText)
    {
        CheckCancellation();
        return ItemProperty.GetRarity(itemText);
    }

    public int CountMatchingAffixes(string itemText, string rules)
    {
        CheckCancellation();
        return AffixMatcher.Count(itemText, AffixMatcher.Rules(rules));
    }

    [Obsolete("Use UseCurrency instead.")]
    public void UseAlteration(int slot)
    {
        UseCurrency(nameof(CraftOptions.OrbOfAlteration), slot);
    }

    [Obsolete("Use UseCurrency instead.")]
    public void UseAugmentation(int slot)
    {
        UseCurrency(nameof(CraftOptions.OrbOfAugmentation), slot);
    }

    public void UseCurrency(string currency, int slot)
    {
        CheckSlot(slot);
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("请指定通货坐标名称。", nameof(currency));
        PropertyInfo? property = typeof(CraftOptions).GetProperty(currency);
        if (property?.PropertyType != typeof(RelativePoint)
            || currency == nameof(CraftOptions.InventoryOrigin)
            || currency == nameof(CraftOptions.InventoryStep))
            throw new ArgumentException("未知的通货坐标名称。", nameof(currency));
        RelativePoint point = (RelativePoint)property.GetValue(options)!;
        if (!point.IsValid)
            throw new InvalidOperationException($"通货坐标 {currency} 无效。");
        game.UseCurrency(point, options.SlotPoint(slot), options.IntervalMs, token);
    }

    public void CheckCancellation() => token.ThrowIfCancellationRequested();

    private void CheckSlot(int slot)
    {
        CheckCancellation();
        if (!POECraftMaster.Modules.Bag.BagManager.Instance.IsValidSlot(slot) || !options.SelectedSlots.Contains(slot))
            throw new ArgumentOutOfRangeException(nameof(slot), "格子必须属于本次任务选中的背包格。");
    }
}
