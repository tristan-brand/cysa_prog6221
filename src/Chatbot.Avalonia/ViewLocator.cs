using System;
using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Chatbot.Avalonia.ViewModels;

namespace Chatbot.Avalonia;

/// <summary>
/// Resolves Avalonia views for matching view models in the development/testing desktop host.
/// </summary>
/// <remarks>
/// See <see href="https://docs.avaloniaui.net/docs/concepts/view-locator">Avalonia view locator documentation</see>
/// for the view-model-to-view resolution pattern.
/// </remarks>
/// <author>Tristan Brand</author>
[RequiresUnreferencedCode(
    "Default implementation of ViewLocator involves reflection which may be trimmed away.",
    Url = "https://docs.avaloniaui.net/docs/concepts/view-locator")]
public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param)
    {
        if (param is null)
            return null;

        var name = param.GetType().FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);
        var type = Type.GetType(name);

        if (type != null)
        {
            return (Control)Activator.CreateInstance(type)!;
        }

        return new TextBlock { Text = "Not Found: " + name };
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}
