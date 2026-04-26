using ST10467724_POE_ChatBot.Contracts;
using Microsoft.CognitiveServices.Speech;

namespace ST10467724_POE_ChatBot.Output;

/// <summary>
/// Sends chatbot output to a text-to-speech destination by wrapping an Azure Speech synthesizer or a supplied speech delegate.
/// Reference package: Microsoft.CognitiveServices.Speech.
/// </summary>
/// <remarks>
/// This sink keeps session code independent from the Azure Speech SDK by exposing the same
/// output contract whether speech is provided by a real <see cref="SpeechSynthesizer"/> or a test delegate.
/// </remarks>
/// <author>Tristan Brand</author>
public sealed class TtsOutputSink : IOutputSink, IAsyncDisposable
{
    private readonly Func<string, CancellationToken, Task> _speakTextAsync;
    private readonly SpeechSynthesizer? _synthesizer;
    private bool _disposed;

    public TtsOutputSink(Func<string, CancellationToken, Task> speakTextAsync)
    {
        ArgumentNullException.ThrowIfNull(speakTextAsync);
        _speakTextAsync = speakTextAsync;
    }

    public TtsOutputSink(SpeechSynthesizer synthesizer)
    {
        ArgumentNullException.ThrowIfNull(synthesizer);
        _synthesizer = synthesizer;
        _speakTextAsync = (text, ct) => SpeakWithAzureAsync(synthesizer, text, ct);
    }

    public static TtsOutputSink FromEnvironment(string? voiceName = "en-US-JennyNeural")
    {
        string? key = Environment.GetEnvironmentVariable("AZURE_SPEECH_KEY");
        string? region = Environment.GetEnvironmentVariable("AZURE_SPEECH_REGION");

        if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(region))
        {
            throw new InvalidOperationException(
                "Set AZURE_SPEECH_KEY and AZURE_SPEECH_REGION.");
        }

        SpeechConfig config = SpeechConfig.FromSubscription(key, region);
        if (!string.IsNullOrWhiteSpace(voiceName))
        {
            config.SpeechSynthesisVoiceName = voiceName;
        }

        return new TtsOutputSink(new SpeechSynthesizer(config));
    }

    public Task InitializeAsync(CancellationToken ct = default)
    {
        // The speech SDK is ready after construction, so initialization is currently a no-op.
        return Task.CompletedTask;
    }

    public Task PostConversationUpdateAsync(ConversationUpdate update, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(update);

        return WriteTextAsync(update.LatestMessage.Body, ct);
    }

    public Task WriteTextAsync(string text, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        return _speakTextAsync(text, ct);
    }

    public ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return ValueTask.CompletedTask;
        }

        _synthesizer?.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }

    private static async Task SpeakWithAzureAsync(
        SpeechSynthesizer synthesizer, string text, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        SpeechSynthesisResult result = await synthesizer.SpeakTextAsync(text);

        if (result.Reason == ResultReason.SynthesizingAudioCompleted)
        {
            return;
        }

        if (result.Reason == ResultReason.Canceled)
        {
            SpeechSynthesisCancellationDetails details = SpeechSynthesisCancellationDetails.FromResult(result);
            throw new InvalidOperationException(
                $"TTS canceled: {details.Reason} | {details.ErrorDetails}");
        }

        throw new InvalidOperationException($"Unexpected TTS result: {result.Reason}");
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }
}
