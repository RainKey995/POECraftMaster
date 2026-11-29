using MoonSharp.Interpreter;

namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    public bool HasAccountConfig { get; private set; }

    private void RegisterAccountConfig()
    {
        _configBindings["bind_config_account"] = script =>
        {
            HasAccountConfig = true;
            return DynValue.NewTable(new Table(script));
        };
    }
}