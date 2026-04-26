using ST10467724_POE_ChatBot.Contracts;
using ST10467724_POE_ChatBot.Output;

namespace ST10467724_POE_ChatBot.Core;

/// <summary>
/// Coordinates a conversation between hosts, controls turn-taking, records history,
/// and routes exchanged messages through the configured output sink.
/// </summary>
/// <remarks>
/// In the project ownership model, Session is the conversation layer. It owns
/// conversation orchestration, including participant connection state, turn order,
/// message routing, transcript history, and session termination.
/// </remarks>
/// <author>Tristan Brand</author>
/// <seealso cref="Startup.AppRunner"/>
/// <seealso cref="Ui.TerminalGuiChatApp"/>
public class Session(IOutputSink output, Host h1, Host h2)
{
    private readonly IOutputSink _output = output;

    /// <summary>
    /// Gets the first host participating in the session.
    /// </summary>
    public Host H1 { get; private set; } = h1;

    /// <summary>
    /// Gets the second host participating in the session.
    /// </summary>
    public Host H2 { get; private set; } = h2;

    /// <summary>
    /// Gets the unique identifier for this session.
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid();

    /// <summary>
    /// Maintains a chronological history of all messages exchanged in this session.
    /// </summary>
    private readonly List<ChatMessage> _history = [];

    /// <summary>
    /// Synchronizes access to the message history to ensure thread safety when multiple hosts may be producing turns concurrently.
    /// </summary>
    private readonly object _historyLock = new();

    // The UI renders from snapshots so it never enumerates the live list while turns are being processed.
    public IReadOnlyList<ChatMessage> GetHistorySnapshot()
    {
        lock (_historyLock)
        {
            return _history.ToList();
        }
    }

    private bool CanContinue(CancellationToken ct)
    {
        return !ct.IsCancellationRequested
            && H1.Status == Host.ConnectionStatus.CONNECTED
            && H2.Status == Host.ConnectionStatus.CONNECTED;
    }

    private void Terminate()
    {
        H1.Disconnect();
        H2.Disconnect();
    }

    private async Task ConversationLoop(Host sender, Host receiver, CancellationToken ct)
    {
        while (CanContinue(ct))
        {
            TurnResult turn = await sender.ProduceTurnAsync(receiver.Id, ct);

            if (turn.Action == TurnAction.TerminateSession)
            {
                Terminate();
                break;
            }

            if (turn.Action == TurnAction.SendMessage && turn.Message is null)
            {
                throw new InvalidOperationException(
                    $"TurnResult invalid: {sender.Name} returned SendMessage with null Message.");
            }

            ChatMessage msg = turn.Message!;

            ConversationUpdate update;

            // History is updated before the output sink refreshes the UI so the latest message is always visible.
            lock (_historyLock)
            {
                _history.Add(msg);
                update = new ConversationUpdate(_history.ToList(), msg);
            }

            await _output.PostConversationUpdateAsync(update, ct);
            receiver.ReceiveMessage(msg);

            (sender, receiver) = (receiver, sender);
        }
    }

    /// <summary>
    /// Starts the session, initializes the output sink, and runs the conversation loop
    /// until the session is terminated or canceled.
    /// </summary>
    /// <param name="ct">A token that can be used to cancel the session.</param>
    public async Task RunAsync(CancellationToken ct = default)
    {
        Host sender = H1;
        Host receiver = H2;

        H1.Connect(Id);
        H2.Connect(Id);

        try
        {
            await _output.InitializeAsync(ct);
            await ConversationLoop(sender, receiver, ct);
        }
        catch (OperationCanceledException)
        {
            Terminate();
            throw;
        }
        catch (InvalidOperationException)
        {
            Terminate();
            throw;
        }
        finally
        {
            Terminate();
        }
    }
}
