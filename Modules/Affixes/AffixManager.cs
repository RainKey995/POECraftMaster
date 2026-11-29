using ImGuiNET;
using System.Numerics;
using POECraftMaster.Crafting;
using POECraftMaster.Modules.Configs;
using POECraftMaster.Singleton;

namespace POECraftMaster.Modules.Affixes;

internal sealed class AffixManager : Singleton<AffixManager>
{
    private CraftProfileStore Store => ConfigurationManager.Instance.Profiles;
    public string TargetAffixes = "";
    private string _name = "";
    private string _filter = "";
    private string _selectedProfile = "";
    private string _message = "";

    public void RenderTarget()
    {
        ImGui.TextUnformatted("目标词缀（每行一条，按包含文本匹配）");
        ImGui.InputTextMultiline("##affixes", ref TargetAffixes, 16384, new Vector2(-1, 140));
    }
    public void RenderProfiles()
    {
        if (!Store.Profiles.ContainsKey(_selectedProfile))
            _selectedProfile = "";
        ImGui.Text("词缀方案");
        ImGui.InputText("筛选", ref _filter, 128);
        if (ImGui.BeginCombo("方案", _selectedProfile))
        {
            foreach (string name in Store.Profiles.Keys.Order())
                if (AffixMatcher.Sparse(name, _filter) && ImGui.Selectable(name, name == _selectedProfile))
                    _selectedProfile = name;
            ImGui.EndCombo();
        }
        if (ImGui.Button("应用方案")) RunUiAction(() => ApplySelected());
        ImGui.SameLine();
        if (ImGui.Button("删除方案")) ImGui.OpenPopup("删除方案确认");
        bool confirmOpen = true;
        if (ImGui.BeginPopupModal("删除方案确认", ref confirmOpen, ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.Text($"删除方案：{_selectedProfile}？");
            if (ImGui.Button("确认删除"))
            {
                RunUiAction(() => { Store.Delete(_selectedProfile); _selectedProfile = ""; });
                ImGui.CloseCurrentPopup();
            }
            ImGui.SameLine();
            if (ImGui.Button("取消")) ImGui.CloseCurrentPopup();
            ImGui.EndPopup();
        }
        ImGui.InputText("方案名称", ref _name, 256);
        if (ImGui.Button("保存当前方案")) RunUiAction(() =>
        {
            Save(_name);
            _selectedProfile = _name.Trim();
            _message = "方案已保存（同名方案更新）。";
        });
    }

    private void ApplySelected()
    {
        if (!Store.Profiles.TryGetValue(_selectedProfile, out global::POECraftMaster.Crafting.CraftOptions? options))
            throw new ArgumentException("请先选择方案。");
        TargetAffixes = options.Affixes ?? "";
        _name = _selectedProfile;
        _message = "目标词缀已应用。";
    }

    private void Save(string name)
    {
        global::POECraftMaster.Crafting.CraftOptions options = Store.Profiles.TryGetValue(name.Trim(), out global::POECraftMaster.Crafting.CraftOptions? existing)
            ? existing : new CraftOptions();
        Store.Save(name, options with { Mode = CraftMode.Alteration, Affixes = TargetAffixes });
    }
    private void RunUiAction(Action action)
    {
        try { action(); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException
            or InvalidOperationException or System.Text.Json.JsonException
            or NotSupportedException)
        {
            _message = e.Message;
        }
    }

}
