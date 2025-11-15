using ToastAvalonia;

namespace Toast.Avalonia.Demo.ViewModels;

public class CustomToastViewModel : ToastComponentViewModelBase
{
    public string Message { get; }
    public string IconPath { get; }

    public CustomToastViewModel(string message, string iconPath = "🎉")
    {
        Message = message;
        IconPath = iconPath;
    }
}
