using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media.Transformation;

namespace ToastAvalonia.Views;

internal partial class ToastComponent : UserControl
{
    private bool _isActive;

    public static readonly DirectProperty<ToastComponent, bool> IsActiveProperty = AvaloniaProperty.RegisterDirect<ToastComponent, bool>(
        nameof(IsActive),
        o => o.IsActive, (o, v) => o.IsActive = v);
    
    public bool IsActive
    {
        get => _isActive;
        private set => SetAndRaise(IsActiveProperty, ref _isActive, value);
    }

    private int _displayIndex;
    public static readonly DirectProperty<ToastComponent,int> DisplayIndexProperty = AvaloniaProperty.RegisterDirect<ToastComponent,int>(
        nameof(DisplayIndex), o => o.DisplayIndex, (o, v) => o.SetDisplayIndex(v), defaultBindingMode: BindingMode.TwoWay);

    public int DisplayIndex
    {
        get => _displayIndex;
        set => SetDisplayIndex(value);
    }

    private void SetDisplayIndex(int value)
    {
        SetAndRaise(DisplayIndexProperty, ref _displayIndex, value);
        OnDisplayIndexChanged(_displayIndex);
    }

    private void OnDisplayIndexChanged(int index)
    {
        UpdateTransform(index, false);
    }

    public void OnParentHover(bool isHovered)
    {
        UpdateTransform(DisplayIndex, isHovered);   
    }
    
    private void UpdateTransform(int index, bool isHovered)
    {
        if (index < 0)
        {
            Opacity = 0;
            RenderTransform = TransformOperations.Parse("translate(0px, 12px)");
        }
        else
        {
            if (isHovered)
            {
                var translateY = -index * 70;
            
                Opacity = 1;
                RenderTransform = TransformOperations.Parse($"translate(0px, {translateY}px) scale(1.0, 1.0)");
            }
            else
            {
                var translateY = -index * 12;
                var scale = (1 - index * 0.05).ToString().Replace(",", ".");

                Opacity = 1;
                RenderTransform = TransformOperations.Parse($"translate(0px, {translateY}px) scale({scale}, {scale})");
            }
        }
    }

    public ToastComponent()
    {
        InitializeComponent();
    }
}