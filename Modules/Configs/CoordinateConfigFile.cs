using POECraftMaster.Crafting;
using System.Text.Json;

namespace POECraftMaster.Modules.Configs;

public static class CoordinateConfigFile
{
    public static string DefaultPath => ConfigurationManager.CoordinatesPath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new TwoDecimalFloatConverter() }
    };

    public static CoordinateConfig Load(string path)
    {
        global::POECraftMaster.Modules.Configs.CoordinateConfig config = JsonSerializer.Deserialize<CoordinateConfig>(File.ReadAllText(path), JsonOptions)
            ?? throw new JsonException("坐标配置不能为空。");
        config.Validate();
        return config;
    }

    public static void Save(string path, CoordinateConfig config)
    {
        config.Validate();
        string fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        string temporary = fullPath + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(config, JsonOptions));
        File.Move(temporary, fullPath, true);
    }
}
