namespace ST10467724_POE_ChatBot.Config.Validation;

/// <summary>
/// Defines validation behavior for strongly typed configuration models before they are used at runtime.
/// </summary>
/// <typeparam name="T">The configuration type to validate.</typeparam>
/// <author>Tristan Brand</author>
public interface IConfigValidator<T> where T : class
{
    /// <summary>
    /// Validates the supplied configuration instance and throws when required values are missing or invalid.
    /// </summary>
    /// <param name="config">The configuration object to validate.</param>
    void Validate(T config);
}
