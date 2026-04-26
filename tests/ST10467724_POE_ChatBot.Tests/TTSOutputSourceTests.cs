using ST10467724_POE_ChatBot.Contracts;
using ST10467724_POE_ChatBot.Core;
using ST10467724_POE_ChatBot.Output;
using Xunit;

namespace ST10467724_POE_ChatBot.Tests;

/// <summary>
/// Verifies text-to-speech output behavior and Azure environment validation paths.
/// Reference package: xUnit.
/// </summary>
/// <author>Codex</author>
/// <moderator>Tristan Brand</moderator>
public class TTSOutputSourceTests
{
    [Fact]
    public async Task PostConversationUpdateAsync_UsesLatestMessageBody()
    {
        string? captured = null;
        TtsOutputSink output = new(async (text, _) =>
        {
            captured = text;
            await Task.CompletedTask;
        });

        ChatMessage message = new("Hello from host", Guid.NewGuid(), "Alice", Guid.NewGuid());
        ConversationUpdate update = new([message], message);

        await output.PostConversationUpdateAsync(update);

        Assert.Equal("Hello from host", captured);
    }

    [Fact]
    public async Task WriteTextAsync_Throws_OnWhitespace()
    {
        TtsOutputSink output = new((_, _) => Task.CompletedTask);

        await Assert.ThrowsAsync<ArgumentException>(() => output.WriteTextAsync("   "));
    }

    [Fact]
    public async Task WriteTextAsync_Throws_WhenCanceled()
    {
        TtsOutputSink output = new((_, _) => Task.CompletedTask);
        using CancellationTokenSource cts = new();
        cts.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => output.WriteTextAsync("hello", cts.Token));
    }

    [Fact]
    public void FromEnvironment_Throws_WhenSettingsMissing()
    {
        string? originalKey = Environment.GetEnvironmentVariable("AZURE_SPEECH_KEY");
        string? originalRegion = Environment.GetEnvironmentVariable("AZURE_SPEECH_REGION");

        try
        {
            Environment.SetEnvironmentVariable("AZURE_SPEECH_KEY", null);
            Environment.SetEnvironmentVariable("AZURE_SPEECH_REGION", null);

            Assert.Throws<InvalidOperationException>(() => TtsOutputSink.FromEnvironment());
        }
        finally
        {
            Environment.SetEnvironmentVariable("AZURE_SPEECH_KEY", originalKey);
            Environment.SetEnvironmentVariable("AZURE_SPEECH_REGION", originalRegion);
        }
    }
}
