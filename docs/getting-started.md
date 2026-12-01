# Getting started

![A stack of toasts](media/hero.png)

## 1. Install

```bash
dotnet add package Toast.Avalonia
```

The package version follows Avalonia's, so pick the one that matches your app:

| Your app uses | Install | Targets |
|---|---|---|
| Avalonia 11.1 or later 11.x | `dotnet add package Toast.Avalonia --version 11.1.0` | .NET Standard 2.0, .NET 8, .NET 10 |
| Avalonia 12.2.1 or later 12.x | `dotnet add package Toast.Avalonia --version 12.2.1` | .NET 8, .NET 10 |

Both are built from the same source and behave the same. Avalonia 12 no longer supports .NET Standard, so the
12.x package targets .NET 8 and .NET 10 only.

## 2. Add a `Toaster` to your window

The `Toaster` draws the toasts. Put it **last** in the window's root `Grid`, so it covers the whole window and
floats above your content. It takes no space and lets clicks through wherever there is no toast.

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:toast="clr-namespace:ToastAvalonia;assembly=Toast.Avalonia">
  <Grid>
    <!-- your content -->

    <toast:Toaster />
  </Grid>
</Window>
```

## 3. Register the service

With `Microsoft.Extensions.DependencyInjection`:

```csharp
var services = new ServiceCollection();
services.AddToasts();
services.AddTransient<MainWindowViewModel>();
var provider = services.BuildServiceProvider();
```

`AddToasts()` registers `IToastService` (to show toasts) and `IToastStore` (what the `Toaster` reads) as one
shared singleton. That is the same instance a `<toast:Toaster />` listens to by default, so there is nothing to bind.

## 4. Show a toast

```csharp
public class MainWindowViewModel(IToastService toasts)
{
    public void Save()
    {
        // … save
        toasts.Success("Event has been created", "Sunday, December 03, 2023 at 9:00 AM");
    }
}
```

`IToastService` is safe to call from any thread, for example after an `await` that resumed on the thread pool.

### Without a DI container

The static `Toast` class talks to the same shared service:

```csharp
using ToastAvalonia;

Toast.Success("Event has been created");
```

It is handy in code-behind and small apps. In view models, prefer the injected `IToastService`: you can swap it
for a fake in tests (see [Architecture](architecture.md#testing-your-view-models)).

## Next

- [Usage](usage.md) for every kind of toast
- [Configuration](configuration.md) to change position, timing and colors
