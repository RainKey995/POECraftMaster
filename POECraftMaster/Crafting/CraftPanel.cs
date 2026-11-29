using POECraftMaster.Modules.Affixes;
using POECraftMaster.Modules.Bag;
using POECraftMaster.Modules.Configs;
using POECraftMaster.Lua;
using System.Numerics;
using System.Reflection;
using ImGuiNET;
using POECraftMaster.Tools;

namespace POECraftMaster.Crafting;

internal sealed class CraftPanel(CraftProfileStore store)
{
    private static readonly string Title = $"POECraftMaster {typeof(CraftPanel).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}";
    private readonly CraftProfileStore _store = store;
    private readonly CalculatorPanel _calculator = new();
    private readonly LuaStrategyPanel _lua = new();
    private string _message = "";
    private CraftMode _mode;
    private int _matches = 1, _interval = 100, _attempts = 1000;
    private bool _augmentation;
    private IntPtr _alterationIcon, _augmentationIcon;

    public void Initialize(Func<string, IntPtr> loadImage)
    {
        BagManager.Instance.InitializeImages(loadImage);

        _alterationIcon = loadImage("Currency/currencyrerollmagic.png");
        _augmentationIcon = loadImage("Currency/currencyaddmodtomagic.png");
        _message = _store.Status;
    }

    public void Render(CraftRunner runner, Action<CraftOptions> start,
        Action<CraftOptions, string, LuaBindings> startLua, OverlaySettingsPanel? settings)
    {
        ImGui.TextUnformatted(Title);
        ImGui.SameLine();
        ImGui.TextDisabled("功能栏");
        ImGui.Separator();
        if (ImGui.BeginTabBar("craft modes"))
        {
            bool hotkeyPanelVisible = false;
            if (ImGui.BeginTabItem("改造 + 增幅"))
            {
                _mode = CraftMode.Alteration;
                DrawEditor(runner, start);
                ImGui.EndTabItem();
            }
            if (ImGui.BeginTabItem("重铸 + 机会"))
            {
                _mode = CraftMode.ScouringAndChance;
                DrawEditor(runner, start);
                ImGui.EndTabItem();
            }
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

    private void DrawEditor(CraftRunner runner, Action<CraftOptions> start)
    {
        global::POECraftMaster.Crafting.CraftProgress progress = runner.Progress;
        int[] rejectedSlots = !progress.Running && _mode == CraftMode.Alteration
            ? progress.RejectedSlots : [];
        bool columns = ImGui.GetContentRegionAvail().X >= 900;
        bool table = ImGui.BeginTable("craft layout", columns ? 2 : 1, ImGuiTableFlags.Resizable);
        if (!table) return;
        ImGui.TableNextColumn();
        ImGui.BeginChild("craft inputs", new Vector2(0, columns ? 0 : 680));
        if (_mode == CraftMode.Alteration)
        {
            ImGui.Image(_alterationIcon, new Vector2(32), Vector2.Zero, Vector2.One,
                new Vector4(1, 1, 1, ImGui.GetStyle().Alpha), Vector4.Zero);
            ImGui.SameLine();
            ImGui.Image(_augmentationIcon, new Vector2(32), Vector2.Zero, Vector2.One,
                new Vector4(1, 1, 1, ImGui.GetStyle().Alpha), Vector4.Zero);
            AffixManager.Instance.RenderTarget();
            ImGui.SliderInt("匹配条数", ref _matches, 1, 2);
            ImGui.Checkbox("每次改造后使用增幅石", ref _augmentation);
        }
        else
        {
            ImGui.TextWrapped("按选中的背包格子依次重铸、机会。读取到传奇装备时跳过，达到每格次数后进入下一格。");
        }
        ImGui.SliderInt("操作间隔（毫秒）", ref _interval, 50, 2000);
        ImGui.InputInt("每格次数上限", ref _attempts);
        BagManager.Instance.RenderSelection("craft bag", rejectedSlots);
        ImGui.Separator();
        ImGui.TextWrapped("开始前请打开游戏背包和通货仓库。每次开始后，按住鼠标左键拖动框选完整仓库区域，松开后制作；Esc / F12 / 右键取消选择。制作中请勿移动仓库。F12、托盘“停止制作”或显示快捷键可停止；切出游戏也会停止。");
        if (ImGui.Button("开始制作"))
        {
            RunUiAction(() => start(WithEditor(new CraftOptions())));
        }
        ImGui.EndChild();

        ImGui.TableNextColumn();
        // With a single-column table this starts the next row; keep it scrollable on small windows.
        ImGui.BeginChild("craft profiles", new Vector2(0, columns ? 0 : 500));
        if (_mode == CraftMode.Alteration)
        {
            AffixManager.Instance.RenderProfiles();
            ImGui.Separator();
        }
        ImGui.TextWrapped(progress.Message);
        ImGui.Text($"完成 {progress.Completed}/{progress.Total}，已执行 {progress.Attempts} 轮");
        ImGui.TextWrapped(_message);
        if (!string.IsNullOrEmpty(progress.ItemText) && ImGui.CollapsingHeader("最近读取的装备"))
            ImGui.TextWrapped(progress.ItemText);
        ImGui.EndChild();
        ImGui.EndTable();
    }

    private CraftOptions WithEditor(CraftOptions options) => options with
    {
        Mode = _mode,
        Affixes = AffixManager.Instance.TargetAffixes,
        RequiredMatches = _matches,
        IntervalMs = _interval,
        MaxAttempts = _attempts,
        UseAugmentation = _augmentation,
        SelectedSlots = BagManager.Instance.SelectedSlots
    };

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
