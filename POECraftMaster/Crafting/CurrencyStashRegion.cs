using System.Drawing;
using System.Windows.Forms;

namespace POECraftMaster.Crafting;

internal static class CurrencyStashRegion
{
    public static Rectangle FromDrag(Point start, Point end, Size clientSize)
    {
        int x1 = Math.Clamp(start.X, 0, clientSize.Width), y1 = Math.Clamp(start.Y, 0, clientSize.Height);
        int x2 = Math.Clamp(end.X, 0, clientSize.Width), y2 = Math.Clamp(end.Y, 0, clientSize.Height);
        return Rectangle.FromLTRB(Math.Min(x1, x2), Math.Min(y1, y2), Math.Max(x1, x2), Math.Max(y1, y2));
    }

    public static void Validate(Rectangle region, Size clientSize)
    {
        if (region.Width < 16 || region.Height < 16 || !new Rectangle(Point.Empty, clientSize).Contains(region))
            throw new ArgumentException("请拖动框选游戏客户区内的完整通货仓库区域。");
    }
}
