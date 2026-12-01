using System;

namespace ToastAvalonia;

/// <summary>A button shown inside a toast, such as "Undo".</summary>
public sealed class ToastAction
{
    /// <summary>Creates a toast button.</summary>
    /// <param name="label">The button text.</param>
    /// <param name="onClick">What to run when the button is clicked.</param>
    public ToastAction(string label, Action? onClick = null)
    {
        Label = label ?? throw new ArgumentNullException(nameof(label));
        OnClick = onClick;
    }

    /// <summary>The button text.</summary>
    public string Label { get; }

    /// <summary>What to run when the button is clicked.</summary>
    public Action? OnClick { get; }

    /// <summary>
    /// Whether clicking the button also dismisses the toast. Defaults to <c>true</c>.
    /// Only applies to <see cref="ToastOptions.Action"/>: the cancel button always dismisses.
    /// </summary>
    public bool DismissOnClick { get; set; } = true;
}
