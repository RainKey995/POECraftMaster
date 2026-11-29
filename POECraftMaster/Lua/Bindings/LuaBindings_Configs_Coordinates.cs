using MoonSharp.Interpreter;

namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    public bool HasCoordinatesConfig { get; private set; }

    private void RegisterCoordinatesConfig()
    {
        _configBindings["bind_config_coordinates"] = script =>
        {
            HasCoordinatesConfig = true;
            global::MoonSharp.Interpreter.Table values = new Table(script);
            values["coordinates_path"] = POECraftMaster.Modules.Configs.ConfigurationManager.Instance.ActiveCoordinatesPath;
            return DynValue.NewTable(values);
        };
    }
}