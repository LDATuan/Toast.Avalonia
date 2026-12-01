using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace ToastAvalonia.Themes;

/// <summary>The default look of toasts. Override any brush by key in <c>Toaster.Resources</c>.</summary>
internal sealed partial class ToasterStyles : Styles
{
    public ToasterStyles()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
