using CommunityToolkit.Mvvm.ComponentModel;

namespace Chatbot.Avalonia.ViewModels;

/// <summary>
/// Base type for Avalonia view models using CommunityToolkit observable state.
/// </summary>
/// <remarks>
/// Reference package: CommunityToolkit.Mvvm.
/// See <see href="https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/">MVVM Toolkit documentation</see>
/// for observable object support.
/// </remarks>
/// <author>Tristan Brand</author>
public abstract class ViewModelBase : ObservableObject
{
}
