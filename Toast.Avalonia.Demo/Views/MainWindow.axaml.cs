using System;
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

    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        ToastAvalonia.Views.Toast.Show("Event has been created", $"Sunday, December {new Random().Next(1, 31)}");
    }

    private void CustomButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var customViewModel = new CustomToastViewModel($"Custom toast message! {DateTime.Now:HH:mm:ss}", "🚀");
        ToastAvalonia.Views.Toast.Show(customViewModel);
    }
}