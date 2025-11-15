using Avalonia.Controls;
using Avalonia.Media;
using ToastAvalonia.Views;

namespace Toast.Avalonia.Demo.Views;

public partial class CustomToastViewProperties : UserControl, IToastViewProperties
{
    public CustomToastViewProperties()
    {
        InitializeComponent();
    }

    public IBrush ToastBackgroundColor { get; } = new SolidColorBrush(Colors.LightCoral);
    public IBrush ToastBorderBrushColor { get; } = new SolidColorBrush(Colors.LightCoral);
}
