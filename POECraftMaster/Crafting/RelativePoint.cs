using System.Drawing;

namespace POECraftMaster.Crafting;

public readonly record struct RelativePoint(float X, float Y)
{
    public bool IsValid => float.IsFinite(X) && float.IsFinite(Y) && X > 0 && X < 1 && Y > 0 && Y < 1;
    public Point ToScreen(Rectangle bounds) => new(bounds.Left + (int)(bounds.Width * X),
        bounds.Top + (int)(bounds.Height * Y));
}
