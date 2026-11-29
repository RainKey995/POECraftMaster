using POECraftMaster.Crafting;
using System.Text.Json;

namespace POECraftMaster.Modules.Configs;

// This DTO is deliberately separate from CraftOptions so the file format can evolve independently.
public sealed record CalibrationPoint
{
    public string CnName { get; init; } = "";
    public required float X { get; init; }
    public required float Y { get; init; }

    public static CalibrationPoint From(RelativePoint point) => new() { X = point.X * 100, Y = point.Y * 100 };
    public RelativePoint ToRelative() => new(X / 100, Y / 100);
}
