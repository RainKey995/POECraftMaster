using POECraftMaster.Crafting;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace POECraftMaster.Modules.Configs;
public sealed partial class CraftProfileStore
{
    // Coordinates belong to coordinates.json, separate from affix recipes.
    private sealed record ProfileSettings
    {
        public CraftMode Mode { get; init; }
        public string Affixes { get; init; } = "";
        public int RequiredMatches { get; init; } = 1;
        public int IntervalMs { get; init; } = 100;
        public bool UseAugmentation { get; init; }
        public int MaxAttempts { get; init; } = 1000;
        public int[] SelectedSlots { get; init; } = [];

        public static ProfileSettings FromOptions(CraftOptions options) => new()
        {
            Mode = options.Mode,
            Affixes = options.Affixes,
            RequiredMatches = options.RequiredMatches,
            IntervalMs = options.IntervalMs,
            UseAugmentation = options.UseAugmentation,
            MaxAttempts = options.MaxAttempts,
            SelectedSlots = options.SelectedSlots?.ToArray()!
        };
        public CraftOptions ToOptions() => new()
        {
            Mode = Mode,
            Affixes = Affixes,
            RequiredMatches = RequiredMatches,
            IntervalMs = IntervalMs,
            UseAugmentation = UseAugmentation,
            MaxAttempts = MaxAttempts,
            SelectedSlots = SelectedSlots.ToArray()
        };
    }
}