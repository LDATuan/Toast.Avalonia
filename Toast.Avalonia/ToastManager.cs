using System.Collections.ObjectModel;

namespace ToastAvalonia;

public static class ToastManager
{
    public static ObservableCollection<Toast> Toasts { get; } = new();
}