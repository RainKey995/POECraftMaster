using POECraftMaster.Crafting;
using POECraftMaster.Singleton;

namespace POECraftMaster.Modules.Bag;

public sealed partial class BagManager : Singleton<BagManager>
{
    public const int Columns = 12;
    public const int Rows = 5;
    public const int SlotCount = Columns * Rows;
    private readonly bool[] _selection = new bool[SlotCount];

    public int[] SelectedSlots => GetSelectedSlots(_selection);

    public void ApplySelection(IEnumerable<int> slots) => ApplySelection(_selection, slots);

    public bool IsValidSlot(int slot) => slot >= 0 && slot < SlotCount;

    public int GetSlot(int column, int row)
    {
        if (column < 0 || column >= Columns || row < 0 || row >= Rows)
            throw new ArgumentOutOfRangeException(nameof(column), "背包行列超出范围。");
        return column * Rows + row;
    }

    public RelativePoint GetSlotPoint(int slot, RelativePoint origin, RelativePoint step)
    {
        if (!IsValidSlot(slot))
            throw new ArgumentOutOfRangeException(nameof(slot));
        return new RelativePoint(origin.X + slot / Rows * step.X, origin.Y + slot % Rows * step.Y);
    }

    public int[] GetSelectedSlots(bool[] selection)
    {
        if (selection.Length != SlotCount)
            throw new ArgumentException("背包选择数组长度无效。", nameof(selection));
        return Enumerable.Range(0, SlotCount).Where(slot => selection[slot]).ToArray();
    }

    public void ApplySelection(bool[] selection, IEnumerable<int> slots)
    {
        if (selection.Length != SlotCount)
            throw new ArgumentException("背包选择数组长度无效。", nameof(selection));
        Array.Fill(selection, false);
        foreach (int slot in slots)
            if (IsValidSlot(slot))
                selection[slot] = true;
    }
}
