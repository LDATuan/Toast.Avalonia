using Avalonia.Media;

namespace ToastAvalonia.Views;

public interface IToastViewProperties
{
    IBrush ToastBackgroundColor { get; }
    IBrush ToastBorderBrushColor { get; }
}