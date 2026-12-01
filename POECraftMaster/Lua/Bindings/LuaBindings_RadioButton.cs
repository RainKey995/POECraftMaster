using ImGuiNET;
using MoonSharp.Interpreter;

namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    private readonly Dictionary<string, bool> _radioButtons = new(StringComparer.Ordinal);

    private void BindRadioButton(Table api)
    {
        api["bind_radioButton"] = DynValue.NewCallback((_, args) =>
        {
            string label = args.AsType(0, "bind_radioButton", DataType.String).String;
            if (string.IsNullOrWhiteSpace(label))
                throw new ScriptRuntimeException("Radio button label must not be empty.");
            if (!_radioButtons.TryGetValue(label, out bool selected))
            {
                if (_frozen)
                    throw new ScriptRuntimeException("Radio buttons must be registered when loading the script.");
                selected = args.Count > 1 && !args[1].IsNil()
                    && args.AsType(1, "bind_radioButton", DataType.Boolean).Boolean;
                if (selected && _radioButtons.ContainsValue(true))
                    throw new ScriptRuntimeException("Only one radio button can be selected by default.");
                _radioButtons.Add(label, selected);
            }
            return DynValue.NewBoolean(selected);
        });
    }

    private void RenderRadioButtons()
    {
        foreach (string label in _radioButtons.Keys.ToArray())
        {
            if (ImGui.RadioButton(label, _radioButtons[label]))
            {
                foreach (string key in _radioButtons.Keys.ToArray())
                    _radioButtons[key] = key == label;
            }
        }
    }

    private void CopyRadioButtonsTo(LuaBindings snapshot)
    {
        foreach ((string label, bool selected) in _radioButtons)
            snapshot._radioButtons.Add(label, selected);
    }
}
