using POECraftMaster.Crafting;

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

    public int CountMatchingAffixes(string itemText, string rules)
    {
        CheckCancellation();
        return AffixMatcher.Count(itemText, AffixMatcher.Rules(rules));
    }

    public void UseAlteration(int slot)
    {
        CheckSlot(slot);
        game.UseCurrency(options.OrbofAlteration, options.SlotPoint(slot), options.IntervalMs, token);
    }

    public void UseAugmentation(int slot)
    {
        CheckSlot(slot);
        game.UseCurrency(options.OrbofAugmentation, options.SlotPoint(slot), options.IntervalMs, token);
    }

    public void CheckCancellation() => token.ThrowIfCancellationRequested();

    private void CheckSlot(int slot)
    {
        CheckCancellation();
        if (!POECraftMaster.Modules.Bag.BagManager.Instance.IsValidSlot(slot) || !options.SelectedSlots.Contains(slot))
            throw new ArgumentOutOfRangeException(nameof(slot), "格子必须属于本次任务选中的背包格。");
    }
}
