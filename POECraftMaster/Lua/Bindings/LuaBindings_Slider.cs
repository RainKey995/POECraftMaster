using ImGuiNET;
using MoonSharp.Interpreter;

namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    private readonly Dictionary<string, Slider> _sliders = new(StringComparer.Ordinal);


    private void BindSlider(Table api)
    {
        api["bind_slider"] = DynValue.NewCallback((_, args) =>
        {
            string label = args.AsType(0, "bind_slider", DataType.String).String;
            if (!_sliders.TryGetValue(label, out var slider))
            {
                if (_frozen)
                    throw new ScriptRuntimeException("Slider must be registered when loading the script.");
                int minimum = Number(args, 1, 1);
                int maximum = Number(args, 2, 10);
                int initial = Number(args, 3, minimum);
                if (string.IsNullOrWhiteSpace(label) || minimum > maximum || initial < minimum || initial > maximum)
                    throw new ScriptRuntimeException("Invalid slider label, range or default.");
                slider = new Slider(minimum, maximum, initial);
                _sliders.Add(label, slider);
            }
            return DynValue.NewNumber(slider.Value);
        });
    }
    
    

    private static int Number(CallbackArguments args, int index, int fallback)
    {
        if (index >= args.Count || args[index].IsNil())
            return fallback;
        double value = args.AsType(index, "bind_slider", DataType.Number).Number;
        if (!double.IsFinite(value) || value < int.MinValue || value > int.MaxValue || value != Math.Truncate(value))
            throw new ScriptRuntimeException("Slider arguments must be integers.");
        return (int)value;
    }

    private void RenderSliders()
    {
        foreach (var (label, slider) in _sliders)
            ImGui.SliderInt(label, ref slider.Value, slider.Minimum, slider.Maximum);
    }

    private void CopySlidersTo(LuaBindings snapshot)
    {
        foreach (var (label, slider) in _sliders)
            snapshot._sliders.Add(label, new Slider(slider.Minimum, slider.Maximum, slider.Value));
    }

    private sealed class Slider(int minimum, int maximum, int value)
    {
        public int Minimum { get; } = minimum;
        public int Maximum { get; } = maximum;
        public int Value = value;
    }
}
