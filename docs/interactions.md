# Interactions

![The demo tour](media/demo.gif)

## Hover

Moving the pointer over the stack expands it and **pauses every timer**, so nothing disappears while someone is
reading. Timers continue where they stopped when the pointer leaves.

## Swipe

Drag a toast towards the edge it sits on (down at the bottom, up at the top), or sideways towards its corner
(left for `*Left` positions, right for `*Right`). Centered toasts only swipe vertically.

A swipe dismisses the toast when it travels 45 px, or when it is flicked quickly. A drag in any other direction
stretches a little and springs back. Timers are paused while a toast is held.

Swiping is off for loading toasts and for toasts with `Dismissible = false`.

## Keyboard

`Alt+T` (the `Toaster.Hotkey`) expands the stack and pauses timers, the same as hovering. Press it again or
press `Escape` to collapse.

## Timers

| Toast | Closes after |
|---|---|
| Any type | `ToastOptions.Duration`, else `Toaster.Duration` (4 s) |
| Loading | Never, until it is updated or dismissed |
| `Duration = Timeout.InfiniteTimeSpan` | Never, until it is dismissed |

Updating a toast in place (same id) restarts its timer with the new duration.

## Stacking

- The newest toast is in front. Up to `VisibleToasts` toasts are visible. Older toasts stay alive, hidden, and come
  back into view as newer ones leave.
- Toasts behind the front one are cut to its height and fade their text, so the stack stays tidy whatever their size.
- Dismissed toasts slide towards the edge and fade, and the rest of the stack closes the gap.
