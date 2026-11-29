using MoonSharp.Interpreter;

namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    private bool _frozen;

    public void Bind(Table api)
    {
        BindSlider(api);
        BindConfigs(api);
    }

    public void Render()
    {
        RenderSliders();
        RenderBag();
        RenderAffixes();
    }

    public LuaBindings Snapshot()
    {
        global::POECraftMaster.Lua.LuaBindings snapshot = new LuaBindings { _frozen = true };
        CopySlidersTo(snapshot);
        CopyConfigsTo(snapshot);
        CopyBagTo(snapshot);
        CopyAffixesTo(snapshot);
        return snapshot;
    }
}
