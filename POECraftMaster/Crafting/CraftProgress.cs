using System.Drawing;

namespace POECraftMaster.Crafting;

public sealed record CraftProgress(bool Running = false, string Message = "就绪", int Completed = 0,
    int Total = 0, int Attempts = 0, int Slot = -1, string ItemText = "")
{
    public int[] RejectedSlots { get; init; } = [];
}
