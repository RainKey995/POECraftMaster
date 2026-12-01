using MoonSharp.Interpreter;

namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    private bool _frozen;

    public void Bind(Table api)
    {
        BindSlider(api);
        BindRadioButton(api);
        BindCheckbox(api);
        BindConfigs(api);
    }

    public void Render()
    {
        RenderSliders();
        RenderRadioButtons();
        RenderCheckboxes();
        RenderBag();
        RenderAffixes();
    }

    public LuaBindings Snapshot()
    {
        LuaBindings snapshot = new LuaBindings { _frozen = true };
        CopySlidersTo(snapshot);
        CopyRadioButtonsTo(snapshot);
        CopyCheckboxesTo(snapshot);
        CopyConfigsTo(snapshot);
        CopyBagTo(snapshot);
        CopyAffixesTo(snapshot);
        return snapshot;
    }
}
