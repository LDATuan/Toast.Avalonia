using System;
using System.Threading;

namespace ToastAvalonia;

/// <summary>Per-toast settings. Anything left unset falls back to the <see cref="Toaster"/> defaults.</summary>
public sealed class ToastOptions
{
    /// <summary>
    /// A stable id. Showing a toast with the id of a toast still on screen updates that toast in place
    /// instead of adding a new one.
    /// </summary>
    public string? Id { get; set; }

    /// <summary>
    /// How long the toast stays before closing on its own. <see cref="Timeout.InfiniteTimeSpan"/> keeps it until dismissed.
    /// Defaults to <see cref="Toaster.Duration"/>.
    /// </summary>
    public TimeSpan? Duration { get; set; }

    /// <summary>The primary button.</summary>
    public ToastAction? Action { get; set; }

    /// <summary>The secondary button. Clicking it always dismisses the toast.</summary>
    public ToastAction? Cancel { get; set; }

    /// <summary>Whether the user can close the toast by swiping or with the close button. Defaults to <c>true</c>.</summary>
    public bool Dismissible { get; set; } = true;

    /// <summary>Shows a close button. Defaults to <see cref="Toaster.CloseButton"/>.</summary>
    public bool? CloseButton { get; set; }

    /// <summary>Colors the toast by its type. Defaults to <see cref="Toaster.RichColors"/>.</summary>
    public bool? RichColors { get; set; }

    /// <summary>Replaces the type icon. Any content works: a control, a string, or a view model with a data template.</summary>
    public object? Icon { get; set; }

    /// <summary>Shows the toast only in the <see cref="Toaster"/> whose <see cref="Toaster.ToasterId"/> matches.</summary>
    public string? ToasterId { get; set; }

    /// <summary>Called with the toast id when the toast is dismissed in any way other than its timer running out.</summary>
    public Action<string>? OnDismiss { get; set; }

    /// <summary>Called with the toast id when the toast closes because its timer ran out.</summary>
    public Action<string>? OnAutoClose { get; set; }

    /// <summary>Returns a shallow copy, so a caller's instance is never changed behind its back.</summary>
    public ToastOptions Clone() => (ToastOptions)MemberwiseClone();
}
