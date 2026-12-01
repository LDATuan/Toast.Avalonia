using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ToastAvalonia.Internal;

/// <summary>The standard toast layout: icon, title, description, cancel and action buttons, close button.</summary>
internal sealed partial class DefaultToastView : UserControl
{
    public DefaultToastView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
