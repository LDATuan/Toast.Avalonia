# Configuration

Settings live in two places: the `Toaster` holds the defaults for every toast it shows, and `ToastOptions`
overrides them for one toast.

## `Toaster` properties

| Property | Default | Description |
|---|---|---|
| `Position` | `BottomRight` | Where the stack sits. See [Positions](#positions) |
| `Expand` | `false` | Keep the stack expanded instead of expanding it only on hover |
| `VisibleToasts` | `3` | How many toasts can be seen at once. Older ones wait, hidden, until there is room |
| `Duration` | `4s` | How long a toast stays before closing on its own |
| `RichColors` | `false` | Color success, info, warning and error toasts |
| `CloseButton` | `false` | Show a close button on every dismissible toast |
| `Gap` | `14` | Space between expanded toasts, and how far each collapsed toast peeks out |
| `Offset` | `24` | Distance from the window edges (a `Thickness`) |
| `ToastWidth` | `356` | Toast width. Narrow windows shrink it |
| `Hotkey` | `Alt+T` | Expands the stack from the keyboard. Escape collapses it again |
| `ToasterId` | `null` | Show only toasts sent with the same `ToastOptions.ToasterId` |
| `Store` | shared service | Where toasts come from. See [Architecture](architecture.md#one-hub-or-several) |

```xml
<toast:Toaster Position="TopCenter" RichColors="True" CloseButton="True" Duration="0:0:6" />
```

Every property is a styled property, so it can be bound:

```xml
<toast:Toaster Position="{Binding ToastPosition}" Expand="{Binding ExpandToasts}" />
```

## `ToastOptions`

| Option | Description |
|---|---|
| `Id` | Update the live toast with this id instead of adding a new one |
| `Duration` | Override `Toaster.Duration`. Use `Timeout.InfiniteTimeSpan` to keep the toast until it is dismissed |
| `Action` | The primary button |
| `Cancel` | The secondary button. Always dismisses the toast |
| `Dismissible` | `false` turns off swiping and the close button. Defaults to `true` |
| `CloseButton` | Override `Toaster.CloseButton` for this toast |
| `RichColors` | Override `Toaster.RichColors` for this toast |
| `Icon` | Replace the type icon with any content |
| `ToasterId` | Send the toast to the `Toaster` with this id |
| `OnDismiss` | Called with the id when the toast is dismissed by the user or by code |
| `OnAutoClose` | Called with the id when the toast closes because its time ran out |

Options are copied when you show a toast, so one instance can be reused safely.

## Positions

`TopLeft`, `TopCenter`, `TopRight`, `BottomLeft`, `BottomCenter` and `BottomRight`. At the top, the stack grows
downwards and newer toasts slide in from above.

![Toasts at the top center](media/top-center.png)

## Expanded stack

By default, toasts are stacked and expand while the pointer is over them. Set `Expand="True"` to keep them laid out
one above the other:

![An expanded stack](media/expanded.png)

## Rich colors

```xml
<toast:Toaster RichColors="True" />
```

Or for one toast: `new ToastOptions { RichColors = true }`.

![Rich colors](media/rich-colors.png)

## Close button

```xml
<toast:Toaster CloseButton="True" />
```

![Close buttons on the top left corner of each toast](media/close-button.png)

Loading toasts and toasts with `Dismissible = false` never show one.

## Theming and dark mode

Toasts follow the app's theme variant. To force a theme for toasts only, wrap the toaster:

```xml
<ThemeVariantScope RequestedThemeVariant="Dark">
  <toast:Toaster />
</ThemeVariantScope>
```

![Dark theme with rich colors](media/dark.png)

### Colors

Every color is a resource. Override any of them in `Toaster.Resources`, for one theme or for both:

```xml
<toast:Toaster>
  <toast:Toaster.Resources>
    <ResourceDictionary>
      <ResourceDictionary.ThemeDictionaries>
        <ResourceDictionary x:Key="Light">
          <SolidColorBrush x:Key="ToastBackgroundBrush" Color="#FAFAFA" />
        </ResourceDictionary>
        <ResourceDictionary x:Key="Dark">
          <SolidColorBrush x:Key="ToastBackgroundBrush" Color="#111111" />
        </ResourceDictionary>
      </ResourceDictionary.ThemeDictionaries>
    </ResourceDictionary>
  </toast:Toaster.Resources>
</toast:Toaster>
```

| Key | Used for |
|---|---|
| `ToastBackgroundBrush`, `ToastBorderBrush` | Card |
| `ToastForegroundBrush` | Title, icons, spinner |
| `ToastDescriptionBrush` | Description |
| `ToastActionBackgroundBrush`, `ToastActionForegroundBrush` | Action button |
| `ToastCancelBackgroundBrush`, `ToastCancelForegroundBrush` | Cancel button |
| `Toast{Success,Info,Warning,Error}BackgroundBrush` | Rich colors: card background |
| `Toast{Success,Info,Warning,Error}BorderBrush` | Rich colors: card border |
| `Toast{Success,Info,Warning,Error}ForegroundBrush` | Rich colors: text and icon |

The icons are resources too: `ToastSuccessIcon`, `ToastInfoIcon`, `ToastWarningIcon` and `ToastErrorIcon`
(each a `StreamGeometry`).

## Several toasters

Give each toaster an id and send toasts to it:

```xml
<toast:Toaster ToasterId="editor" Position="BottomCenter" />
```

```csharp
toasts.Info("Saved", options: new ToastOptions { ToasterId = "editor" });
```

A toaster without an id shows only toasts without one.
