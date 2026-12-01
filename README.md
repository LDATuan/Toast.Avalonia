# Toast.Avalonia

An opinionated toast component for Avalonia, modelled on [Sonner](https://sonner.emilkowal.ski/).

![Toast.Avalonia demo](https://raw.githubusercontent.com/LDATuan/Toast.Avalonia/master/docs/media/demo.gif)

[Watch the full demo (MP4)](https://github.com/LDATuan/Toast.Avalonia/raw/master/docs/media/demo.mp4)

- Stacked toasts that expand on hover, with timers paused while you read
- Swipe to dismiss, close button, action and cancel buttons
- Success, info, warning, error and loading toasts, with optional rich colors
- Promise toasts: loading, then success or error, in place
- Custom content through your own views and data templates
- Light and dark themes that follow the app
- Built for MVVM: inject `IToastService`, fake it in tests, call it from any thread

## Installation

```bash
dotnet add package Toast.Avalonia
```

Pick the version that matches your Avalonia major version:

| Your app uses | Install | Targets |
|---|---|---|
| Avalonia 11.1 or later 11.x | `Toast.Avalonia` 11.1.0 | .NET Standard 2.0, .NET 8, .NET 10 |
| Avalonia 12.2.1 or later 12.x | `Toast.Avalonia` 12.2.1 | .NET 8, .NET 10 |

## Quick start

**1. Add a `Toaster`** last in your window's root `Grid`:

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:toast="clr-namespace:ToastAvalonia;assembly=Toast.Avalonia">
  <Grid>
    <!-- your content -->

    <toast:Toaster />
  </Grid>
</Window>
```

**2. Register the service:**

```csharp
services.AddToasts();
```

**3. Show toasts from a view model:**

```csharp
public class MainWindowViewModel(IToastService toasts)
{
    public void Save() => toasts.Success("Event has been created", "Sunday, December 03 at 9:00 AM");
}
```

No container? `Toast.Success("Event has been created")` uses the same service.

## A taste of the API

```csharp
toasts.Show("Event has been created");
toasts.Error("Event has not been created", "Please try again later.");

toasts.Show("Event has been deleted", options: new ToastOptions
{
    Action = new ToastAction("Undo", RestoreEvent)
});

await toasts.Promise(SaveAsync(), "Saving…", n => $"Saved {n} rows", ex => ex.Message);

var id = toasts.Loading("Uploading…");
toasts.Success("Uploaded", options: new ToastOptions { Id = id }); // updates the same toast

toasts.Custom(toastId => new DeploymentToastViewModel(toastId, toasts));
toasts.Dismiss();
```

```xml
<toast:Toaster Position="TopCenter" RichColors="True" CloseButton="True" Expand="False" />
```

![Rich colors](https://raw.githubusercontent.com/LDATuan/Toast.Avalonia/master/docs/media/rich-colors.png)

## Documentation

| | |
|---|---|
| [Getting started](https://github.com/LDATuan/Toast.Avalonia/blob/master/docs/getting-started.md) | Install, set up, first toast |
| [Usage](https://github.com/LDATuan/Toast.Avalonia/blob/master/docs/usage.md) | Types, actions, promises, updates, custom toasts |
| [Configuration](https://github.com/LDATuan/Toast.Avalonia/blob/master/docs/configuration.md) | `Toaster` properties, `ToastOptions`, positions, theming |
| [Interactions](https://github.com/LDATuan/Toast.Avalonia/blob/master/docs/interactions.md) | Hover, swipe, keyboard, timers |
| [Architecture](https://github.com/LDATuan/Toast.Avalonia/blob/master/docs/architecture.md) | Design, dependency injection, threading, testing |
| [Migration](https://github.com/LDATuan/Toast.Avalonia/blob/master/docs/migration.md) | Upgrading from `11.1.0-beta.1` to `11.1.0` |
| [Contributing](https://github.com/LDATuan/Toast.Avalonia/blob/master/docs/contributing.md) | Build, test, regenerate the screenshots and video |

## License

MIT. See [LICENSE](LICENSE).
