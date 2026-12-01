using System;

namespace ToastAvalonia;

/// <summary>A toast that is currently live in an <see cref="IToastStore"/>.</summary>
public sealed class ToastEntry
{
    internal ToastEntry(string id, ToastMessage message)
    {
        Id = id;
        Apply(message);
    }

    /// <summary>The toast id.</summary>
    public string Id { get; }

    /// <summary>The kind of toast.</summary>
    public ToastType Type { get; private set; }

    /// <summary>The first line.</summary>
    public string? Title { get; private set; }

    /// <summary>The secondary text.</summary>
    public string? Description { get; private set; }

    /// <summary>Custom content, or <c>null</c> for a standard toast.</summary>
    public object? Content { get; private set; }

    /// <summary>Per-toast settings.</summary>
    public ToastOptions Options { get; private set; } = new();

    /// <summary>Whether the toast renders custom content instead of the standard layout.</summary>
    public bool IsCustom => Content is not null;

    /// <summary>Raised after the toast was updated in place, for example when a promise settles.</summary>
    public event EventHandler? Updated;

    internal void Update(ToastMessage message)
    {
        Apply(message);
        Updated?.Invoke(this, EventArgs.Empty);
    }

    private void Apply(ToastMessage message)
    {
        Type = message.Type;
        Title = message.Title;
        Description = message.Description;
        Options = message.Options;
        Content = message.ContentFactory?.Invoke(Id);
    }
}
