using ImGuiNET;
using MoonSharp.Interpreter;
using POECraftMaster.Modules.Affixes;

namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    public bool HasAffixes { get; private set; }
    private string? _targetAffixesSnapshot;

    private void RegisterAffixes()
    {
        _configBindings["bind_affixes"] = script =>
        {
            HasAffixes = true;
            global::MoonSharp.Interpreter.Table affixes = new Table(script);
            affixes["target_affixes"] = _targetAffixesSnapshot ?? AffixManager.Instance.TargetAffixes;
            return DynValue.NewTable(affixes);
        };
    }

    private void RenderAffixes()
    {
        if (!HasAffixes)
            return;

        ImGui.PushID("Lua affixes");
        AffixManager.Instance.RenderProfiles();
        AffixManager.Instance.RenderTarget();
        ImGui.PopID();
    }

    private void CopyAffixesTo(LuaBindings snapshot)
    {
        snapshot.HasAffixes = HasAffixes;
        snapshot._targetAffixesSnapshot = _targetAffixesSnapshot ?? AffixManager.Instance.TargetAffixes;
    }
}
