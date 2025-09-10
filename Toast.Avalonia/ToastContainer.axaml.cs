using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.LogicalTree;

namespace ToastAvalonia;

public class ToastContainer : ItemsControl
{
    public ToastContainer()
    {
        PointerEntered += OnPointerEntered;
        PointerExited += OnPointerExited;
    }

    private void OnPointerEntered(object? sender, PointerEventArgs e)
    {
        UpdateOnHover(true);
    }

    private void OnPointerExited(object? sender, PointerEventArgs e)
    {
        UpdateOnHover(false);
    }
    
    private void UpdateOnHover(bool isHovered)
    {
        foreach (var content in this.GetLogicalChildren().OfType<ContentPresenter>())
        {
            if (content.Child is ToastComponent toastComponent)
            {
                toastComponent.OnParentHover(isHovered);
            }
        }
    }
}