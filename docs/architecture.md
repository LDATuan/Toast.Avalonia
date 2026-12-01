# Architecture

The library separates **who asks for toasts** (view models, services) from **who draws them** (the `Toaster`
control). They meet in a small hub, `ToastService`, that can be injected, replaced or faked.

```mermaid
flowchart LR
    VM["View models / services"] -- "IToastService<br/>Show · Dismiss" --> Hub["ToastService"]
    Hub -- "IUiDispatcher" --> UI(("UI thread"))
    Hub -- "IToastStore<br/>Added · Dismissed" --> Toaster["Toaster control"]
    Toaster --> Layout["ToastStackLayout<br/>(stack math)"]
    Toaster --> Item["ToastItem × n"]
    Item --> Timer["PausableTimer"]
    Item --> Swipe["SwipeTracker"]
    Item --> View["DefaultToastView<br/>or custom content"]
```

## Public pieces

| Type | Role |
|---|---|
| `IToastService` | The producer side: `Show(ToastMessage)` and `Dismiss(id)`. Two members, so a fake is trivial |
| `ToastServiceExtensions` | `Show`, `Success`, `Error`, `Loading`, `Custom`, `Promise`… all built on `Show`, so every implementation of `IToastService` gets them |
| `IToastStore` | The consumer side: the live toasts, plus `Added` and `Dismissed` events. Read on the UI thread |
| `ToastService` | The default implementation of both interfaces |
| `IUiDispatcher` | Where `ToastService` runs its changes. `AvaloniaUiDispatcher` posts to Avalonia's UI thread |
| `ToastMessage`, `ToastOptions`, `ToastAction` | What a toast says and how it behaves |
| `ToastEntry` | A live toast, as the store exposes it |
| `Toaster` | The control. Listens to an `IToastStore` |
| `Toast` | A static shortcut to `ToastService.Shared` |

## Inside the `Toaster`

The control only coordinates. Each concern lives in a small internal class:

| Class | Responsibility |
|---|---|
| `ToastStackLayout` | Pure math: where each toast sits, its scale and height, collapsed or expanded, entering or leaving |
| `ToastItem` | One toast: applies the layout with animations, owns its timer and swipe gesture |
| `PausableTimer` | A countdown that pauses and resumes without losing time |
| `SwipeTracker` | Turns pointer movement into an offset and a dismiss decision |
| `ToastViewModel` + `DefaultToastView` | The standard layout: icon, text, buttons |

## Dependency injection

```csharp
services.AddToasts();
```

registers `ToastService.Shared` as `IToastService` and `IToastStore`. A `Toaster` without a `Store` listens to
the same instance, which is why XAML and DI connect without any binding. `AddToasts()` uses `TryAdd`, so
registering your own `IToastService` first wins.

### One hub or several

For an isolated hub, for example one per window, create your own `ToastService`, register it however you like,
and bind the toaster to it:

```xml
<toast:Toaster Store="{Binding Toasts}" />
```

where `Toasts` is the `ToastService` (typed as `IToastStore`) exposed by the window's view model.

## Threading

`ToastService` routes every change through its `IUiDispatcher`. Calling `Show` from a background thread is safe:
the id is returned immediately and the toast appears once the UI thread runs the change. Events on `IToastStore`
are always raised on the UI thread.

## Testing your view models

Fake the service: it only has two members.

```csharp
class FakeToasts : IToastService
{
    public List<ToastMessage> Shown { get; } = [];
    public string Show(ToastMessage message) { Shown.Add(message); return "id"; }
    public void Dismiss(string? id = null) { }
}

[Fact]
public void Saving_shows_a_success_toast()
{
    var toasts = new FakeToasts();
    new EditorViewModel(toasts).Save();

    Assert.Equal(ToastType.Success, Assert.Single(toasts.Shown).Type);
}
```

Or use the real service without a UI thread, through a synchronous dispatcher:

```csharp
class InlineDispatcher : IUiDispatcher { public void Post(Action action) => action(); }

var service = new ToastService(new InlineDispatcher());
var store = (IToastStore)service;
```
