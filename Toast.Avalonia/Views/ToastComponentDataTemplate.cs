using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using ToastAvalonia.ViewModels;
using ToastAvalonia.Views.Converters;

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
        if (param is not ToastComponentViewModelBase) return null;

        var toastComponent = new ToastComponent
        {
            DataContext = param,
        };

        if (param is SimpleToastViewModel simpleToastViewModel)
        {
            toastComponent.ToastContent = new SimpleToastComponent();
            var color = MessageTypeToColorConverter.ConvertToBackground(simpleToastViewModel.MessageType);
            if (!Equals(color.ToImmutable(), Brushes.Transparent))
            {
                toastComponent.ToastBackGround = color;
                toastComponent.ToastBorderBrush = color;
            }
        }
        else
        {
            if (_customToastTemplate?.Build(param) is { } customContent)
            {
                toastComponent.ToastContent = customContent;
                if (customContent is IToastViewProperties toastView)
                {
                    if (!Equals(toastView.ToastBackgroundColor.ToImmutable(), Brushes.Transparent))
                    {
                        toastComponent.ToastBackGround = toastView.ToastBackgroundColor;
                    }
                    if (!Equals(toastView.ToastBorderBrushColor.ToImmutable(), Brushes.Transparent))
                    {
                        toastComponent.ToastBorderBrush = toastView.ToastBorderBrushColor;
                    }
                }
            }
        }

        OnLoaded?.Invoke(toastComponent, EventArgs.Empty);
        return toastComponent;
    }

    public bool Match(object? data)
    {
        return data is ToastComponentViewModelBase;
    }
}