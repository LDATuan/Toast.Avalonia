using System;

namespace ToastAvalonia;

/// <summary>Data for <see cref="IToastStore.Dismissed"/>.</summary>
public sealed class ToastDismissedEventArgs : EventArgs
{
    /// <summary>Creates the event data.</summary>
    public ToastDismissedEventArgs(ToastEntry entry, ToastDismissReason reason)
    {
        Entry = entry;
        Reason = reason;
    }

    /// <summary>The toast that left.</summary>
    public ToastEntry Entry { get; }

    /// <summary>Why it left.</summary>
    public ToastDismissReason Reason { get; }
}
