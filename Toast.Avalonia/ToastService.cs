using ToastAvalonia.ViewModels;

namespace ToastAvalonia;

public static class ToastService
{
    public static void Show(string title, string description, CallBackCommandOption? callBackCommandOption = null, string? callbackButtonName = null)
    {
        var toast = new SimpleToastViewModel(title, description, MessageType.None, callbackButtonName, callBackCommandOption);
        Show(toast);
    }

    public static void ShowSuccess(string title, string description)
    {
        var toast = new SimpleToastViewModel(title, description, MessageType.Success);
        Show(toast);
    }

    public static void ShowInfo(string title, string description)
    {
        var toast = new SimpleToastViewModel(title, description, MessageType.Info);
        Show(toast);
    }

    public static void ShowWarning(string title, string description)
    {
        var toast = new SimpleToastViewModel(title, description, MessageType.Warning);
        Show(toast);
    }

    public static void ShowError(string title, string description)
    {
        var toast = new SimpleToastViewModel(title, description, MessageType.Error);
        Show(toast);
    }

    public static void Show(ToastComponentViewModelBase viewModel)
    {
        Toast.ShowCore(viewModel);
    }
}