using POECraftMaster.Modules.Configs;
using POECraftMaster.Crafting;
using ImGuiNET;

namespace POECraftMaster.Lua;

internal sealed class LuaStrategyPanel
{
    private string[] _files = [];
    private string? _selected;
    private string _message = "";
    private int _slot = 1;
    private int _interval = 100;
    private string? _source;
    private LuaBindings _bindings = new();
    public bool HasHotKeyConfig => _bindings.HasHotKeyConfig;

    public void Render(CraftRunner runner, Action<CraftOptions, string, LuaBindings> start,
        OverlaySettingsPanel? settings)
    {
        ImGui.TextWrapped(ConfigurationManager.LuaDirectoryPath);
        if (ImGui.Button("刷新 Lua 文件") || _files.Length == 0)
            Run(() =>
            {
                _files = Directory.GetFiles(ConfigurationManager.LuaDirectoryPath, "*.lua").Order().ToArray();
                if (_selected != null)
                {
                    if (!_files.Contains(_selected))
                    {
                        _selected = null;
                        _source = null;
                        _bindings = new();
                        _message = "原选中的 Lua 文件已移除。";
                    }
                    else
                        LoadSelectedScript();
                }
            });
        if (ImGui.BeginCombo("Lua 文件", _selected == null ? "请选择方案" : Path.GetFileName(_selected)))
        {
            foreach (string path in _files)
                if (ImGui.Selectable(Path.GetFileName(path), path == _selected))
                {
                    _selected = path;
                    Run(LoadSelectedScript);
                }
            ImGui.EndCombo();
        }
        if (!_bindings.HasBag)
            ImGui.InputInt("目标背包格（1～60）", ref _slot);
        ImGui.TextWrapped("编号按列排列：第一列为 1～5，第二列为 6～10。Lua 中使用零基编号，即此处编号减 1。");
        ImGui.SliderInt("操作间隔（毫秒）", ref _interval, 50, 2000);
        _bindings.Render();
        if (settings != null)
        {
            ImGui.PushID("Lua configuration");
            ImGui.BeginDisabled(runner.Progress.Running);
            if (_bindings.HasHotKeyConfig) settings.RenderHotKeyConfig();
            if (_bindings.HasAccountConfig) settings.RenderAccountConfig();
            if (_bindings.HasCoordinatesConfig) settings.RenderCoordinatesConfig();
            if (_bindings.HasAffixesConfig) settings.RenderAffixesConfig();
            ImGui.EndDisabled();
            ImGui.PopID();
        }
        ImGui.BeginDisabled(runner.Progress.Running || _source == null);
        if (ImGui.Button("执行 Lua 方案"))
            Run(() =>
            {
                int[] slots = _bindings.HasBag ? _bindings.BagSlots : [_slot - 1];
                if (slots.Length == 0)
                    throw new ArgumentException("请先选择背包格子。");
                if (!_bindings.HasBag && !POECraftMaster.Modules.Bag.BagManager.Instance.IsValidSlot(_slot - 1))
                    throw new ArgumentException("请选择 1～60 范围内的格子。");
                string source = _source!;
                if (string.IsNullOrWhiteSpace(source))
                    throw new ArgumentException("Lua 文件为空。");
                start(new CraftOptions
                {
                    Mode = CraftMode.ScouringAndChance,
                    SelectedSlots = slots,
                    IntervalMs = _interval
                }, source, _bindings.Snapshot());
                _message = "";
            });
        ImGui.EndDisabled();
        if (ImGui.Button("停止 Lua 方案"))
            runner.Stop();
        ImGui.TextWrapped(_message);
        ImGui.TextWrapped(runner.Progress.Message);
    }

    private void LoadSelectedScript()
    {
        _source = null;
        _bindings = new();
        string source = File.ReadAllText(_selected!);
        // Legacy scripts have no declaration phase.
        if (source.Contains("poe.bind_slider", StringComparison.Ordinal)
            || source.Contains("poe.bind_config_", StringComparison.Ordinal)
            || source.Contains("poe.bind_bag", StringComparison.Ordinal)
            || source.Contains("poe.bind_affixes", StringComparison.Ordinal))
            _bindings = LuaStrategyRuntime.Instance.LoadBindings(source);
        _source = source;
        _message = "";
    }

    private void Run(Action action)
    {
        try { action(); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException
            or InvalidOperationException or NotSupportedException or MoonSharp.Interpreter.InterpreterException)
        {
            _message = e.Message;
        }
    }
}
