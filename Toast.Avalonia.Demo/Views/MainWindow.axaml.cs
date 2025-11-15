using System;
using ToastAvalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Toast.Avalonia.Demo.ViewModels;

namespace Toast.Avalonia.Demo.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Button_OnClick_Default(object? sender, RoutedEventArgs e)
    {
        ToastService.Show("Event has been created", $"Sunday, December {new Random().Next(1, 31)}");
    }
    
    private void Button_OnClick_Info(object? sender, RoutedEventArgs e)
    {
        ToastService.ShowInfo("Event has been created", $"Sunday, December {new Random().Next(1, 31)}");
    }
    
    private void Button_OnClick_Success(object? sender, RoutedEventArgs e)
    {
        ToastService.ShowSuccess("Event has been created", $"Sunday, December {new Random().Next(1, 31)}");
    }
    
    private void Button_OnClick_Warning(object? sender, RoutedEventArgs e)
    {
        ToastService.ShowWarning("Event has been created", $"Sunday, December {new Random().Next(1, 31)}");
    }
    
    private void Button_OnClick_Error(object? sender, RoutedEventArgs e)
    {
        ToastService.ShowError("Event has been created", $"Sunday, December {new Random().Next(1, 31)}");
    }

    private void CustomButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var customViewModel = new CustomToastViewModel($"Custom toast message! {DateTime.Now:HH:mm:ss}", "🚀");
        ToastService.Show(customViewModel);
    }
}