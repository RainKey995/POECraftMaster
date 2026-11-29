using MoonSharp.Interpreter;

namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    private readonly Dictionary<string, Func<Script, DynValue>> _configBindings = new(StringComparer.Ordinal);

    private void BindConfigs(Table api)
    {
        RegisterHotKeyConfig();
        RegisterAccountConfig();
        RegisterCoordinatesConfig();
        RegisterAffixesConfig();
        RegisterBag();
        RegisterAffixes();
        Table metatable = new Table(api.OwnerScript);
        metatable["__index"] = DynValue.NewCallback((_, args) =>
            args[1].Type == DataType.String && _configBindings.TryGetValue(args[1].String, out Func<Script, DynValue>? binding)
                ? binding(api.OwnerScript) : DynValue.Nil);
        api.MetaTable = metatable;
    }

    private void CopyConfigsTo(LuaBindings snapshot)
    {
        snapshot.HasHotKeyConfig = HasHotKeyConfig;
        snapshot.HasAccountConfig = HasAccountConfig;
        snapshot.HasCoordinatesConfig = HasCoordinatesConfig;
        snapshot.HasAffixesConfig = HasAffixesConfig;
    }
}
