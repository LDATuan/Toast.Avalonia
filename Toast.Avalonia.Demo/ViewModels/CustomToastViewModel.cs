using CommunityToolkit.Mvvm.Input;
using ToastAvalonia;

namespace Toast.Avalonia.Demo.ViewModels;

/// <summary>Content for a custom toast. It gets its own id, so it can close itself.</summary>
public partial class CustomToastViewModel(string toastId, IToastService toasts, string title, string message, string emoji)
{
    public string Title { get; } = title;

    public string Message { get; } = message;

    public string Emoji { get; } = emoji;

    [RelayCommand]
    private void Close() => toasts.Dismiss(toastId);
}
