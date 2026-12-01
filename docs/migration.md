# Migrating from 11.1.0-beta.1 to 11.1.0

The API was redesigned around Sonner and dependency injection. Most changes are renames.

| Before | Now |
|---|---|
| `<toastAvalonia:Toast />` | `<toast:Toaster />` |
| `ToastService.Show(title, description)` | `Toast.Show(title, description)`, or `Show` on an injected `IToastService` |
| `ToastService.ShowSuccess` / `ShowInfo` / `ShowWarning` / `ShowError` | `Success` / `Info` / `Warning` / `Error` |
| `ToastService.Show(viewModel)` | `Custom(viewModel)` |
| `new CallBackCommandOption("Undo", action)` | `new ToastOptions { Action = new ToastAction("Undo", action) }` |
| `ToastComponentViewModelBase` | Any class. Custom content no longer needs a base class |
| `Toast.ToastDataTemplate` | `Toaster.DataTemplates` (or your app's data templates) |
| `CloseDuration` on the view model | `ToastOptions.Duration` |
| `IToastViewProperties` (card colors) | Custom views draw their own card; standard toasts use [theme resources](configuration.md#colors) |

## Behavior changes

- Custom toasts are unstyled: the view draws the whole toast, including its background.
- Clicking an action button now dismisses the toast. Set `DismissOnClick = false` to keep the old behavior.
- Toasts can be shown before the `Toaster` exists; it picks them up when it appears.
- `Toast`/`IToastService` can be called from any thread.
