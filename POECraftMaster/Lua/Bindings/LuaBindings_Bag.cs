using MoonSharp.Interpreter;
using POECraftMaster.Modules.Bag;

namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    private int[]? _bagSnapshot;
    public bool HasBag { get; private set; }
    public int[] BagSlots => _bagSnapshot?.ToArray() ?? BagManager.Instance.SelectedSlots;

    private void RegisterBag()
    {
        _configBindings["bind_bag"] = script =>
        {
            HasBag = true;
            global::MoonSharp.Interpreter.Table bag = new Table(script);
            global::MoonSharp.Interpreter.Table slots = new Table(script);
            foreach (int slot in BagSlots)
                slots.Append(DynValue.NewNumber(slot));
            bag["selected_slots"] = slots;
            bag["columns"] = BagManager.Columns;
            bag["rows"] = BagManager.Rows;
            return DynValue.NewTable(bag);
        };
    }

    private void RenderBag()
    {
        if (!HasBag) return;
        BagManager.Instance.RenderSelection("Lua bag");
    }

    private void CopyBagTo(LuaBindings snapshot)
    {
        snapshot.HasBag = HasBag;
        snapshot._bagSnapshot = BagSlots;
    }
}
