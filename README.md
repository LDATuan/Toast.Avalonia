# Toast.Avalonia

A modern toast notification library for Avalonia applications, providing customizable and elegant notification messages with MVVM support.

## Features

- 🎨 **Multiple Message Types**: Success, Info, Warning, Error, and custom types
- 🎯 **MVVM Support**: Built with MVVM pattern in mind
- 🎨 **Customizable**: Create your own toast views with custom ViewModels
- ⚡ **Easy to Use**: Simple API with static methods
- 🔘 **Callback Support**: Add action buttons to your toasts
- ⏱️ **Auto-dismiss**: Configurable auto-dismiss duration
- 📱 **Cross-platform**: Works on all platforms supported by Avalonia

## Installation

Install the package via NuGet:

```bash
dotnet add package Toast.Avalonia
```

Or via Package Manager:

```
Install-Package Toast.Avalonia
```

## Quick Start

### 1. Add Toast Control to Your Window

Add the `Toast` control to your main window or application root:

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:toastAvalonia="clr-namespace:ToastAvalonia;assembly=Toast.Avalonia">
    
    <Grid>
        <!-- Your content here -->
        
        <toastAvalonia:Toast />
    </Grid>
</Window>
```

### 2. Show Toast Notifications

Use the `ToastService` to display toast notifications:

```csharp
using ToastAvalonia;

// Simple toast
ToastService.Show("Event created", "Your event has been successfully created.");

// Success toast
ToastService.ShowSuccess("Success!", "Operation completed successfully.");

// Info toast
ToastService.ShowInfo("Information", "Here's some useful information.");

// Warning toast
ToastService.ShowWarning("Warning", "Please review your input.");

// Error toast
ToastService.ShowError("Error", "Something went wrong. Please try again.");
```

## Usage Examples

### Basic Toast

```csharp
ToastService.Show("Title", "Description");
```

### Toast with Callback Button

```csharp
var callback = new CallBackCommandOption("Undo", () => 
{
    // Your undo logic here
    Console.WriteLine("Undo action executed!");
});

ToastService.Show("Event deleted", "The event has been deleted.", callback);
```

### Custom Toast Duration

Create a custom ViewModel to control the dismiss duration:

```csharp
public class CustomToastViewModel : ToastComponentViewModelBase
{
    public string Message { get; }
    
    public CustomToastViewModel(string message)
    {
        Message = message;
        CloseDuration = TimeSpan.FromSeconds(10); // Custom duration
    }
}

// Usage
var customToast = new CustomToastViewModel("This toast will stay for 10 seconds");
ToastService.Show(customToast);
```

## Custom Toast Views

You can create completely custom toast views by:

1. **Create a custom ViewModel** that inherits from `ToastComponentViewModelBase`:

```csharp
public class CustomToastViewModel : ToastComponentViewModelBase
{
    public string Message { get; }
    public string IconPath { get; }

    public CustomToastViewModel(string message, string iconPath = "🎉")
    {
        Message = message;
        IconPath = iconPath;
    }
}
```

2. **Create a custom View** (UserControl) for your toast:

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="clr-namespace:YourApp.ViewModels"
             x:DataType="vm:CustomToastViewModel"
             x:Class="YourApp.Views.CustomToastView">
    
    <Border Padding="10">
        <Grid ColumnDefinitions="Auto,*">
            <TextBlock Grid.Column="0" 
                       Text="{Binding IconPath}" 
                       FontSize="24" 
                       VerticalAlignment="Center"
                       Margin="0,0,12,0"/>
            <TextBlock Grid.Column="1" 
                       Text="{Binding Message}" 
                       FontSize="14"
                       VerticalAlignment="Center"
                       TextWrapping="Wrap"/>
        </Grid>
    </Border>
</UserControl>
```

3. **Register the DataTemplate** in your window:

```xml
<toastAvalonia:Toast>
    <toastAvalonia:Toast.ToastDataTemplate>
        <DataTemplate DataType="{x:Type vm:CustomToastViewModel}">
            <views:CustomToastView />
        </DataTemplate>
    </toastAvalonia:Toast.ToastDataTemplate>
</toastAvalonia:Toast>
```

4. **Show your custom toast**:

```csharp
var customToast = new CustomToastViewModel("Custom message!", "🚀");
ToastService.Show(customToast);
```

## API Reference

### ToastService

Static service class for showing toast notifications.

#### Methods

- `Show(string title, string description, CallBackCommandOption? callBackCommandOption = null, string? callbackButtonName = null)`
  - Shows a basic toast notification
  
- `ShowSuccess(string title, string description)`
  - Shows a success toast notification
  
- `ShowInfo(string title, string description)`
  - Shows an info toast notification
  
- `ShowWarning(string title, string description)`
  - Shows a warning toast notification
  
- `ShowError(string title, string description)`
  - Shows an error toast notification
  
- `Show(ToastComponentViewModelBase viewModel)`
  - Shows a custom toast using a ViewModel

### ToastComponentViewModelBase

Base class for all toast ViewModels.

#### Properties

- `Guid Id` - Unique identifier for the toast
- `CancellationTokenSource DismissCancellationTokenSource` - Token source for cancellation
- `Action? OnDismiss` - Optional callback when toast is dismissed
- `TimeSpan CloseDuration` - Duration before auto-dismiss (default: 4 seconds)

### CallBackCommandOption

Represents a callback button option for toasts.

#### Constructor

- `CallBackCommandOption(string label, Action action)`
  - Creates a callback option with a label and action

#### Properties

- `string Label` - Button label text
- `Action Action` - Action to execute when button is clicked

## Requirements

- .NET Standard 2.0 or higher
- Avalonia 11.1.0 or higher

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## Repository

[GitHub Repository](https://github.com/LDATuan/Toast.Avalonia)

