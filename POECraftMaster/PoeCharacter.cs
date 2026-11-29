using System.Text.Json.Serialization;
namespace POECraftMaster;
internal sealed record PoeCharacter(
    [property: JsonPropertyName("name"), JsonRequired] string Name,
    [property: JsonPropertyName("league")] string? League,
    [property: JsonPropertyName("class")] string? Class,
    [property: JsonPropertyName("level")] int Level);