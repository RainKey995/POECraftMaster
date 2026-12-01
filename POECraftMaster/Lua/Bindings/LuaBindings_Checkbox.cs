using ImGuiNET;
using MoonSharp.Interpreter;

namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    private readonly Dictionary<string, bool> _checkboxes = new(StringComparer.Ordinal);

    private void BindCheckbox(Table api)
    {
        api["bind_checkbox"] = DynValue.NewCallback((_, args) =>
        {
            string label = args.AsType(0, "bind_checkbox", DataType.String).String;
            if (string.IsNullOrWhiteSpace(label))
                throw new ScriptRuntimeException("Checkbox label must not be empty.");
            if (!_checkboxes.TryGetValue(label, out bool selected))
            {
                if (_frozen)
                    throw new ScriptRuntimeException("Checkboxes must be registered when loading the script.");
                selected = args.Count > 1 && !args[1].IsNil()
                    && args.AsType(1, "bind_checkbox", DataType.Boolean).Boolean;
                _checkboxes.Add(label, selected);
            }
            return DynValue.NewBoolean(selected);
        });
    }

    private void RenderCheckboxes()
    {
        ImGui.PushID("LuaCheckboxes");
        foreach (string label in _checkboxes.Keys.ToArray())
        {
            bool selected = _checkboxes[label];
            if (ImGui.Checkbox(label, ref selected))
                _checkboxes[label] = selected;
        }
        ImGui.PopID();
    }

    private void CopyCheckboxesTo(LuaBindings snapshot)
    {
        foreach ((string label, bool selected) in _checkboxes)
            snapshot._checkboxes.Add(label, selected);
    }
}
