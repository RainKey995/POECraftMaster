namespace POECraftMaster.Lua;

internal sealed partial class LuaBindings
{
    private sealed class Slider(int minimum, int maximum, int value)
    {
        public int Minimum { get; } = minimum;
        public int Maximum { get; } = maximum;
        public int Value = value;
    }
}
