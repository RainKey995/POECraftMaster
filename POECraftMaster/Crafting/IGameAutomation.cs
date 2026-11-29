using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using POECraftMaster.Helper;

namespace POECraftMaster.Crafting;

public interface IGameAutomation
{
    void SelectCurrencyStash(CancellationToken token) { }
    void Wait(int milliseconds, CancellationToken token);
    void UseCurrency(RelativePoint currency, RelativePoint item, int interval, CancellationToken token);
    string ReadItem(RelativePoint item, CancellationToken token);
}
