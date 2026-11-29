using POECraftMaster.Modules.Configs;
using System;
using System.Windows.Forms;

namespace POECraftMaster;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        _ = ConfigurationManager.Instance;
        using global::POECraftMaster.PoeOverlay overlay = new PoeOverlay();
        using global::POECraftMaster.TrayApplicationContext tray = new TrayApplicationContext(overlay);
        Application.Run(tray);
    }
}
