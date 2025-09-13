using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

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
}