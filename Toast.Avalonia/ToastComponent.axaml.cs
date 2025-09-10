using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Transformation;

namespace ToastAvalonia;

public class ToastComponent : ContentControl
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

    private string _title;
    public static readonly DirectProperty<ToastComponent,string> TitleProperty = AvaloniaProperty.RegisterDirect<ToastComponent,string>(nameof(Title),
        o => o.Title, (o, v) => o.Title = v);
    
    public string Title
    {
        get => _title;
        set => SetAndRaise(TitleProperty, ref _title, value);
    }

    private string _description;
    public static readonly DirectProperty<ToastComponent, string> DescriptionProperty = AvaloniaProperty.RegisterDirect<ToastComponent, string>(
        nameof(Description),
        o => o.Description, (o, v) => o.Description = v);
    
    public string Description
    {
        get => _description;
        private set => SetAndRaise(DescriptionProperty, ref _description, value);
    }
    
    private string _callBackButtonName;
    public static readonly DirectProperty<ToastComponent, string> CallbackButtonName = AvaloniaProperty.RegisterDirect<ToastComponent, string>(
        nameof(CallBackButtonName),
        o => o.CallBackButtonName, (o, v) => o.CallBackButtonName = v);

    public string CallBackButtonName
    {
        get => _callBackButtonName;
        private set => SetAndRaise(CallbackButtonName, ref _callBackButtonName, value);
    }
    
    private ICommand _callBackCommand;
    public static readonly DirectProperty<ToastComponent, ICommand> CallBackCommandProperty = AvaloniaProperty.RegisterDirect<ToastComponent, ICommand>(
        nameof(CallBackCommand),
        o => o.CallBackCommand, (o, v) => o.CallBackCommand = v);

    public ICommand CallBackCommand
    {
        get => _callBackCommand;
        private set => SetAndRaise(CallBackCommandProperty, ref _callBackCommand, value);
    }

    public static readonly StyledProperty<int> DisplayIndexProperty = AvaloniaProperty.Register<ToastComponent, int>(
        nameof(DisplayIndex));

    public int DisplayIndex
    {
        get => GetValue(DisplayIndexProperty);
        private set
        {
            SetValue(DisplayIndexProperty, value); 
            OnDisplayIndexChanged(value);
        }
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
    }
}