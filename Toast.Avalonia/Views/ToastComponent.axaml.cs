using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Transformation;

namespace ToastAvalonia.Views;

internal partial class ToastComponent : UserControl
{
    internal event EventHandler<double>? GetToastHeightHandler;
    public static readonly StyledProperty<IBrush> ToastBackGroundProperty =
        AvaloniaProperty.Register<ToastComponent, IBrush>(nameof(ToastBackGround), Brushes.White);
    
    public IBrush ToastBackGround
    {
        get => GetValue(ToastBackGroundProperty);
        set => SetValue(ToastBackGroundProperty, value);
    }
    
    public static readonly StyledProperty<IBrush> ToastBorderBrushProperty =
        AvaloniaProperty.Register<ToastComponent, IBrush>(nameof(ToastBorderBrush), new SolidColorBrush(Color.FromRgb(230,230,230)));

    public IBrush ToastBorderBrush
    {
        get => GetValue(ToastBorderBrushProperty);
        set => SetValue(ToastBorderBrushProperty, value);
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
        // UpdateTransform(value, false);
    }

    private static string ParseToTransformValue(double value)
    {
        var nfi = new System.Globalization.NumberFormatInfo
        {
            NumberDecimalSeparator = "."
        };
        return value.ToString(nfi);
    }

    public void UpdateTransform(int index, double offset, bool isHovered)
    {
        if (VisualRoot is null) return;

        var translateY = ParseToTransformValue(-offset);
        Opacity = 1;
        if (isHovered)
        {
            RenderTransform = TransformOperations.Parse($"translate(0px, {translateY}px) scale(1.0, 1.0)");
        }
        else
        {
            var scale = ParseToTransformValue(1 - index * 0.05);
            RenderTransform = TransformOperations.Parse($"translate(0px, {translateY}px) scale({scale}, {scale})");
        }
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        var height = Bounds.Height;
        GetToastHeightHandler?.Invoke(this, height);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateTransform(DisplayIndex, 0, false);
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