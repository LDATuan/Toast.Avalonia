using Avalonia;
using Avalonia.Controls;

namespace ToastAvalonia.Views;

internal class ToastPanel : Panel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        foreach (var child in Children)
            child.Measure(availableSize);
        return availableSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var z = Children.Count;

        foreach (var child in Children)
        {
            var desired = child.DesiredSize;
            child.Arrange(new Rect(finalSize.Width - desired.Width, finalSize.Height - desired.Height, desired.Width, desired.Height));

            // put the *newest* item on top
            child.ZIndex = --z;
        }

        return finalSize;
    }
}