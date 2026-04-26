using Microsoft.Extensions.Options;
using ST10467724_POE_ChatBot.Config.Loading;
using ST10467724_POE_ChatBot.Config.Models;
using ST10467724_POE_ChatBot.Config.Validation;
using ST10467724_POE_ChatBot.Services;
using ST10467724_POE_ChatBot.Startup;
using Xunit;

namespace ST10467724_POE_ChatBot.Tests;

/// <summary>
/// Verifies startup orchestration behavior for <see cref="AppRunner"/>, including required path validation.
/// Reference packages: xUnit and Microsoft.Extensions.Options.
/// </summary>
/// <author>Codex</author>
/// <moderator>Tristan Brand</moderator>
public sealed class AppRunnerTests
{
    [Fact]
    public async Task RunAsync_Throws_WhenRequiredPathMissing()
    {
        AppRunner runner = CreateRunner(
            new FakeConfigLoader(),
            new PathsOptions { ConfigFiles = [] },
            new RecordingValidator<PromptConfig>(),
            new RecordingValidator<ChatbotConfig>(),
            new RecordingValidator<DisplayConfig>(),
            new FakeClock(),
            new FakeRandomProvider());

        InvalidOperationException ex = await Assert.ThrowsAsync<InvalidOperationException>(() => runner.RunAsync());

        Assert.Contains(ConfigNames.PromptConfig, ex.Message);
    }

    private static AppRunner CreateRunner(
        IConfigLoader loader,
        PathsOptions paths,
        IConfigValidator<PromptConfig> promptValidator,
        IConfigValidator<ChatbotConfig> chatbotValidator,
        IConfigValidator<DisplayConfig> displayValidator,
        IClock clock,
        IRandomProvider random)
    {
        return new AppRunner(
            loader,
            Options.Create(paths),
            promptValidator,
            chatbotValidator,
            displayValidator,
            clock,
            random);
    }

    private sealed class FakeConfigLoader : IConfigLoader
    {
        public T LoadConfig<T>(string path, string configName) where T : class
            => throw new InvalidOperationException("Config loading should not be reached in this test.");
    }

    private sealed class RecordingValidator<T> : IConfigValidator<T> where T : class
    {
        public List<T> ValidatedItems { get; } = [];

        public void Validate(T config)
        {
            ValidatedItems.Add(config);
        }
    }

    private sealed class FakeClock : IClock
    {
        public DateTime Now { get; init; } = new(2026, 3, 20, 9, 30, 0);
    }

    private sealed class FakeRandomProvider : IRandomProvider
    {
        public int Next(int maxValue) => 0;
    }
}
