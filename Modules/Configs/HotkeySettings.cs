using System.Windows.Forms;

namespace POECraftMaster.Modules.Configs;

internal sealed record HotkeySettings(Keys Key = Keys.F10, bool Control = true,
    bool Alt = true, bool Shift = false);

