using Avalonia.Media;

namespace ToastAvalonia;

public interface IToastViewProperties
{
    IBrush ToastBackgroundColor { get; }
    IBrush ToastBorderBrushColor { get; }
}