using POECraftMaster.Crafting;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace POECraftMaster.Modules.Configs;

public sealed partial class CraftProfileStore
{
    public static string DefaultPath => ConfigurationManager.ProfilesPath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public string FilePath { get; private set; }
    public Dictionary<string, CraftOptions> Profiles { get; private set; } = new(StringComparer.Ordinal);
    public string Status { get; private set; } = "";

    public CraftProfileStore(string? filePath = null)
    {
        FilePath = filePath ?? DefaultPath;
        try
        {
            if (File.Exists(FilePath)) Profiles = ReadProfiles(FilePath);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            Status = $"读取方案失败：{e.Message}（原文件未修改）";
        }
    }

    public void Save(string name, CraftOptions options)
    {
        global::POECraftMaster.Modules.Configs.CraftProfileStore.ProfileSettings profile = ProfileSettings.FromOptions(options);
        Validate(name, profile);
        global::System.Collections.Generic.Dictionary<string, global::POECraftMaster.Crafting.CraftOptions> updated = new Dictionary<string, CraftOptions>(Profiles, StringComparer.Ordinal)
        {
            [name.Trim()] = profile.ToOptions()
        };
        Persist(updated);
    }

    public void Delete(string name)
    {
        global::System.Collections.Generic.Dictionary<string, global::POECraftMaster.Crafting.CraftOptions> updated = new Dictionary<string, CraftOptions>(Profiles, StringComparer.Ordinal);
        updated.Remove(name);
        Persist(updated);
    }

    public void ImportJson(string path)
    {
        global::System.Collections.Generic.Dictionary<string, global::POECraftMaster.Crafting.CraftOptions> imported = ReadProfiles(path);
        global::System.Collections.Generic.Dictionary<string, global::POECraftMaster.Crafting.CraftOptions> updated = new Dictionary<string, CraftOptions>(Profiles, StringComparer.Ordinal);
        foreach ((string name, global::POECraftMaster.Crafting.CraftOptions profile) in imported) updated.TryAdd(name, profile);
        Persist(updated);
        Status = "已导入 JSON 词缀方案（同名方案保留当前版本）。";
    }

    public void ExportJson(string path)
    {
        WriteProfiles(path, Profiles);
        Status = $"词缀方案已导出：{Path.GetFullPath(path)}";
    }

    public void SelectFile(string path)
    {
        string fullPath = Path.GetFullPath(path);
        Profiles = ReadProfiles(fullPath);
        FilePath = fullPath;
        Status = "词缀方案已加载。";
    }

    public void SaveAs(string path)
    {
        string fullPath = Path.GetFullPath(path);
        WriteProfiles(fullPath, Profiles);
        FilePath = fullPath;
        Status = "词缀方案已另存并切换。";
    }

    private static Dictionary<string, CraftOptions> ReadProfiles(string path)
    {
        global::System.Collections.Generic.Dictionary<string, global::POECraftMaster.Modules.Configs.CraftProfileStore.ProfileSettings?> source = JsonSerializer.Deserialize<Dictionary<string, ProfileSettings?>>(File.ReadAllText(path), JsonOptions)
            ?? throw new JsonException("词缀配置不能为空，请使用以方案名称为键的 JSON 对象。");
        global::System.Collections.Generic.Dictionary<string, global::POECraftMaster.Crafting.CraftOptions> profiles = new Dictionary<string, CraftOptions>(StringComparer.Ordinal);
        foreach ((string name, global::POECraftMaster.Modules.Configs.CraftProfileStore.ProfileSettings? profile) in source)
        {
            if (profile == null) throw new JsonException($"词缀方案“{name}”不能为空。");
            Validate(name, profile);
            if (!profiles.TryAdd(name.Trim(), profile.ToOptions()))
                throw new JsonException($"词缀方案名称重复：{name.Trim()}。");
        }
        return profiles;
    }

    private static void Validate(string name, ProfileSettings profile)
    {
        if (string.IsNullOrWhiteSpace(name) || !Enum.IsDefined(profile.Mode)
            || (profile.Mode == CraftMode.Alteration && string.IsNullOrWhiteSpace(profile.Affixes)))
            throw new ArgumentException("请输入有效的方案名称、制作模式和词缀。");
        if (profile.RequiredMatches is < 1 or > 2 || profile.IntervalMs is < 50 or > 2000
            || profile.MaxAttempts is < 1 or > 100000 || profile.SelectedSlots == null
            || profile.SelectedSlots.Any(slot => !POECraftMaster.Modules.Bag.BagManager.Instance.IsValidSlot(slot)))
            throw new ArgumentException($"词缀方案“{name}”的制作参数或背包格子无效。");
    }

    private void Persist(Dictionary<string, CraftOptions> profiles)
    {
        WriteProfiles(FilePath, profiles);
        Profiles = profiles;
        Status = "方案已保存。";
    }

    private static void WriteProfiles(string path, Dictionary<string, CraftOptions> profiles)
    {
        string fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        global::System.Collections.Generic.Dictionary<string, global::POECraftMaster.Modules.Configs.CraftProfileStore.ProfileSettings> document = profiles.ToDictionary(p => p.Key, p => ProfileSettings.FromOptions(p.Value), StringComparer.Ordinal);
        string temporary = fullPath + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(document, JsonOptions));
        File.Move(temporary, fullPath, true);
    }
}
