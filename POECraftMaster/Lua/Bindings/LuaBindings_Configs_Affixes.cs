using MoonSharp.Interpreter;

namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    public bool HasAffixesConfig { get; private set; }

    private void RegisterAffixesConfig()
    {
        _configBindings["bind_config_affixes"] = script =>
        {
            HasAffixesConfig = true;
            global::MoonSharp.Interpreter.Table values = new Table(script);
            values["profiles_path"] = POECraftMaster.Modules.Configs.ConfigurationManager.Instance.Profiles.FilePath;
            return DynValue.NewTable(values);
        };
    }
}