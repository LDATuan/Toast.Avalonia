# Usage

Every method below is an extension method on `IToastService` and returns the toast id. The static `Toast` class
has the same methods (`Toast.Success(...)` and so on).

## Plain toast

```csharp
toasts.Show("Event has been created");
toasts.Show("Event has been created", "Sunday, December 03, 2023 at 9:00 AM");
```

## Types

```csharp
toasts.Success("Event has been created");
toasts.Info("Be at the area 10 minutes before the event time");
toasts.Warning("Event start time cannot be earlier than 8am");
toasts.Error("Event has not been created", "Please try again later.");
```

![Success, info, warning and error toasts](media/types.png)

Turn on [rich colors](configuration.md#rich-colors) to color them by type:

![The same toasts with rich colors](media/rich-colors.png)

## Action and cancel buttons

```csharp
toasts.Show("Event has been deleted", "Sunday, December 03, 2023 at 9:00 AM", new ToastOptions
{
    Action = new ToastAction("Undo", () => RestoreEvent()),
    Cancel = new ToastAction("Close")
});
```

![A toast with Undo and Close buttons](media/action.png)

Clicking either button runs its callback and dismisses the toast. To keep the toast open after the action runs:

```csharp
Action = new ToastAction("Copy again", CopyLink) { DismissOnClick = false }
```

## Loading and promises

A loading toast shows a spinner and never closes on its own:

```csharp
var id = toasts.Loading("Uploading 3 files…");
```

`Promise` does the bookkeeping for you: it shows a loading toast while a task runs, then turns that same toast
into a success or error toast.

```csharp
await toasts.Promise(
    SaveEventAsync(),
    loading: "Saving event…",
    success: count => $"Saved {count} attendees",
    error: ex => $"Could not save: {ex.Message}");
```

![A loading toast above a finished one](media/promise.png)

`Promise` returns the task you passed in, so `await` still throws if the task fails. If you only want the toast,
you can ignore the result. For a `Task` without a result, `success` is a plain string:

```csharp
_ = toasts.Promise(SyncAsync(), "Syncing…", "Synced", ex => "Sync failed");
```

## Updating a toast

Showing a toast with the id of a toast that is still on screen updates it in place. The stack keeps its order, the
height animates, and the timer starts over.

```csharp
var id = toasts.Loading("Uploading…");
// later
toasts.Success("Uploaded", options: new ToastOptions { Id = id });
```

You can also choose the id yourself, for example to keep a single "Connection lost" toast no matter how often it is
raised:

```csharp
toasts.Warning("Connection lost", options: new ToastOptions { Id = "connection" });
```

## Dismissing

```csharp
toasts.Dismiss(id); // one toast
toasts.Dismiss();   // every toast
```

To know when a toast leaves:

```csharp
new ToastOptions
{
    OnDismiss = id => Log("closed by the user or by code"),
    OnAutoClose = id => Log("timed out")
}
```

## Custom toasts

A custom toast renders your own content and nothing else: no card, no padding, no close button. Pass a view model
and give the `Toaster` a data template for it:

```csharp
toasts.Custom(id => new DeploymentToastViewModel(id, toasts));
```

```xml
<toast:Toaster>
  <toast:Toaster.DataTemplates>
    <DataTemplate DataType="vm:DeploymentToastViewModel">
      <views:DeploymentToastView />
    </DataTemplate>
  </toast:Toaster.DataTemplates>
</toast:Toaster>
```

The factory receives the toast id, so the content can close itself:

```csharp
public partial class DeploymentToastViewModel(string toastId, IToastService toasts)
{
    [RelayCommand]
    private void Close() => toasts.Dismiss(toastId);
}
```

You can also pass a control directly: `toasts.Custom(new MyToastView())`.

![Custom toasts stacked](media/custom.png)

Custom toasts stack, swipe and time out like any other. Two tips for the view:

- **Give the card a thin border and a neutral shadow**, for example `BorderBrush="#33FFFFFF"` and
  `BoxShadow="0 4 12 0 #33000000"`. Cards with one solid color otherwise merge into one shape when they stack.
- **No need to turn off clipping.** App themes clip every `UserControl`, which would cut a shadow into a pale
  rectangle. Inside a `Toaster`, custom views are left unclipped, unless you set `ClipToBounds="True"` on the view
  yourself.

## Icons

Replace the type icon with any content: a `PathIcon`, an image, a string, or a view model with a template.

```csharp
toasts.Success("Copied", options: new ToastOptions { Icon = new PathIcon { Data = copyGeometry } });
```
