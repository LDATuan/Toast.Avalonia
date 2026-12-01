using System;
using System.Collections.Generic;

namespace ToastAvalonia;

/// <summary>
/// The live toasts, as seen by whatever renders them (a <see cref="Toaster"/>).
/// Members are used on the UI thread and events are raised there.
/// </summary>
public interface IToastStore
{
    /// <summary>The live toasts, oldest first.</summary>
    IReadOnlyList<ToastEntry> Toasts { get; }

    /// <summary>Raised when a new toast arrives. Updates in place raise <see cref="ToastEntry.Updated"/> instead.</summary>
    event EventHandler<ToastEntry>? Added;

    /// <summary>Raised when a toast leaves.</summary>
    event EventHandler<ToastDismissedEventArgs>? Dismissed;

    /// <summary>Dismisses a toast on behalf of the user or its timer.</summary>
    void Dismiss(string id, ToastDismissReason reason);
}
