using MoonSharp.Interpreter;

namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    public bool HasHotKeyConfig { get; private set; }

    private void RegisterHotKeyConfig()
    {
        _configBindings["bind_config_hotkey"] = script =>
        {
            HasHotKeyConfig = true;
            return DynValue.NewTable(new Table(script));
        };
    }
}