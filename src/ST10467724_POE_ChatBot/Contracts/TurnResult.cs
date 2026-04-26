using ST10467724_POE_ChatBot.Core;

namespace ST10467724_POE_ChatBot.Contracts;

/// <summary>
/// Represents the outcome of a host turn, including the requested session action and any generated message.
/// </summary>
/// <param name="Action">The action the session should perform next.</param>
/// <param name="Message">The message payload to route when the action is <see cref="TurnAction.SendMessage"/>.</param>
/// <author>Tristan Brand</author>
public sealed record TurnResult(TurnAction Action, ChatMessage? Message = null);
