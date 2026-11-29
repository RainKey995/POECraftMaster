using POECraftMaster.Crafting;
using System.Text.Json;

namespace POECraftMaster.Modules.Configs;

// Keep percentage coordinates numeric while writing exactly two decimal places.
internal sealed class TwoDecimalFloatConverter : System.Text.Json.Serialization.JsonConverter<float>
{
    public override float Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.GetSingle();

    public override void Write(Utf8JsonWriter writer, float value, JsonSerializerOptions options)
        => writer.WriteRawValue(value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
}
