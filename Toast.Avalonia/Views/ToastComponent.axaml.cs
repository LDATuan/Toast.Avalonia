using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Media.Transformation;

namespace ToastAvalonia.Views;

internal partial class ToastComponent : UserControl
{
    public static readonly StyledProperty<IBrush> ToastBackGroundProperty =
        AvaloniaProperty.Register<ToastComponent, IBrush>(nameof(ToastBackGround));

    public IBrush ToastBackGround
    {
        get => GetValue(ToastBackGroundProperty);
        set => SetValue(ToastBackGroundProperty, value);
    }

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
        UpdateTransform(value, false);
    }

    public void OnParentHover(bool isHovered)
    {
        UpdateTransform(DisplayIndex, isHovered);
    }

    private void UpdateTransform(int index, bool isHovered)
    {
        if (VisualRoot is null) return;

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

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateTransform(DisplayIndex, false);
    }
    
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        RenderTransform = TransformOperations.Parse("translate(0px, 12px))");
        Opacity = 0;
        base.OnDetachedFromVisualTree(e);
    }

    public static readonly StyledProperty<Control?> ToastContentProperty =
        AvaloniaProperty.Register<ToastComponent, Control?>(nameof(ToastContent));

    public Control? ToastContent
    {
        get => GetValue(ToastContentProperty);
        set => SetValue(ToastContentProperty, value);
    }

    public ToastComponent()
    {
        InitializeComponent();
    }
}