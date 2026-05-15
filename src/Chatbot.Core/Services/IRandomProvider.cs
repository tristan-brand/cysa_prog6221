namespace Chatbot.Core.Services;

/// <summary>
/// Abstracts random number generation so response selection can be tested deterministically.
/// </summary>
/// <author>Tristan Brand</author>
public interface IRandomProvider
{
    int Next(int maxValue);
}
