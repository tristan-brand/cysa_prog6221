namespace ST10467724_POE_ChatBot.Config.Loading;

/// <summary>
/// Defines a service that loads a named configuration model from a file path.
/// </summary>
/// <author>Tristan Brand</author>
public interface IConfigLoader
{
    T LoadConfig<T>(string path, string configName) where T : class;
}
