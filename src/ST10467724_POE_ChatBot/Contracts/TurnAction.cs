namespace ST10467724_POE_ChatBot.Contracts;

/// <summary>
/// Defines the action a conversation host wants the session to perform for its next turn.
/// </summary>
/// <author>Tristan Brand</author>
public enum TurnAction
{
    SendMessage,
    TerminateSession
}
