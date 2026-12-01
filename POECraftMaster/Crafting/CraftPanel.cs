using POECraftMaster.Modules.Bag;
using POECraftMaster.Lua;
using System.Reflection;
using ImGuiNET;
using POECraftMaster.Tools;

namespace POECraftMaster.Crafting;

internal sealed class CraftPanel
{
    private static readonly string Title = $"POECraftMaster {typeof(CraftPanel).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}";
    private readonly CalculatorPanel _calculator = new();
    private readonly LuaStrategyPanel _lua = new();
    public void Initialize(Func<string, IntPtr> loadImage)
    {
        BagManager.Instance.InitializeImages(loadImage);
    }

    public void Render(CraftRunner runner,
        Action<CraftOptions, string, LuaBindings> startLua, OverlaySettingsPanel? settings)
    {
        ImGui.TextUnformatted(Title);
        ImGui.SameLine();
        ImGui.TextDisabled("功能栏");
        ImGui.Separator();
        if (ImGui.BeginTabBar("craft modes"))
        {
            bool hotkeyPanelVisible = false;
            if (ImGui.BeginTabItem("计算器"))
            {
                _calculator.Render();
                ImGui.EndTabItem();
            }
            if (ImGui.BeginTabItem("Lua 方案"))
            {
                _lua.Render(runner, startLua, settings);
                hotkeyPanelVisible = _lua.HasHotKeyConfig;
                ImGui.EndTabItem();
            }
            if (settings != null && ImGui.BeginTabItem("设置"))
            {
                settings.Render();
                hotkeyPanelVisible = true;
                ImGui.EndTabItem();
            }
            if (!hotkeyPanelVisible)
                settings?.CancelRecording();
            ImGui.EndTabBar();
        }
    }

}
