using Chatbot.Core.Config.Models;
using Chatbot.Core.Conversation.Context;
using Chatbot.Core.Services;

namespace Chatbot.Core.Conversation.Response;

/// <summary>
/// In-progress response refactor composer excluded from the current release build.
/// </summary>
/// <author>Tristan Brand</author>
public sealed class Composer
{
    public string Compose(PromptContext context)
    {
        var response = ConfigureResponse(context);
        return response.Text;
    }
    public Response ConfigureResponse(PromptContext context)
    {
        var response = new Response();
        return response;
    }

    public void SetTone(Response response, Tone tone)
    {
        response.Tone = tone;
    }

}