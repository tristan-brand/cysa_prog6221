using System.Text.Json;

namespace ST10467724_POE_ChatBot.Config.Loading;

/// <summary>
/// Loads JSON configuration files from disk, resolves relative paths, and deserializes them into strongly typed models.
/// </summary>
/// <remarks>
/// Reference package: System.Text.Json from the .NET runtime.
/// </remarks>
/// <author>Tristan Brand</author>
public sealed class ConfigLoader : IConfigLoader
{
    private static readonly JsonSerializerOptions JsonOptions
    = new() { PropertyNameCaseInsensitive = true };
    private readonly string _basePath;

    public ConfigLoader(string basePath)
    {
        if (string.IsNullOrWhiteSpace(basePath))
        {
            throw new ArgumentException("Base path cannot be null or empty.", nameof(basePath));
        }

        _basePath = Path.GetFullPath(basePath);
    }

    public T LoadConfig<T>(string path, string configName) where T : class
    {
        string fullPath = ResolvePath(path);

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"{configName} file not found.", fullPath);
        }

        try
        {
            string json = File.ReadAllText(fullPath);

            return JsonSerializer.Deserialize<T>(
                json, JsonOptions) ?? throw new InvalidOperationException($"{configName} configuration could not be parsed.");
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                $"{configName} configuration contains invalid JSON at '{fullPath}'.",
                ex);
        }
    }

    private string ResolvePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new InvalidOperationException($"Configuration path ({path}) is missing.");
        }

        if (Path.IsPathRooted(path))
        {
            return Path.GetFullPath(path);
        }

        return Path.GetFullPath(Path.Combine(_basePath, path));
    }
}
