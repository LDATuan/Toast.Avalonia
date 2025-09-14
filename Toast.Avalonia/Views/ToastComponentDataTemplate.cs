using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using ToastAvalonia.ViewModels;

namespace ToastAvalonia.Views;

internal class ToastComponentDataTemplate : IDataTemplate
{
    private readonly IDataTemplate? _customToastTemplate;
    public event EventHandler? OnLoaded;

    public ToastComponentDataTemplate(IDataTemplate? customToastTemplate)
    {
        _customToastTemplate = customToastTemplate;
    }

    public Control? Build(object? param)
    {
        if (param is not IToastViewModel) return null;

        var toastComponent = new ToastComponent
        {
            DataContext = param,
            ToastBackGround = Brushes.White
        };

        if (param is SimpleToastViewModel)
        {
            toastComponent.ToastContent = new SimpleToastComponent();
        }
        else
        {
            if (_customToastTemplate?.Build(param) is { } customContent)
            {
                toastComponent.ToastContent = customContent;
                if (customContent is IToastViewProperties toastView && !Equals(toastView.ToastBackgroundColor.ToImmutable(), Brushes.Transparent))
                {
                    toastComponent.ToastBackGround = toastView.ToastBackgroundColor;
                }
            }
        }

        OnLoaded?.Invoke(toastComponent, EventArgs.Empty);
        return toastComponent;
    }

    public bool Match(object? data)
    {
        return data is IToastViewModel;
    }
}