namespace ST10467724_POE_ChatBot.Services;

/// <summary>
/// Provides random values by delegating to <see cref="Random.Shared"/>.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class SystemRandomProvider : IRandomProvider
{
    public int Next(int maxValue) => Random.Shared.Next(maxValue);
}
