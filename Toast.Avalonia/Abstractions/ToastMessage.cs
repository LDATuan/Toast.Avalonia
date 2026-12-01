using System;

namespace ToastAvalonia;

/// <summary>Everything needed to show one toast. Immutable once created.</summary>
public sealed class ToastMessage
{
    /// <summary>Creates a standard toast with a title, an optional description and an icon chosen by <paramref name="type"/>.</summary>
    public ToastMessage(ToastType type, string? title, string? description = null, ToastOptions? options = null)
    {
        Type = type;
        Title = title;
        Description = description;
        Options = options?.Clone() ?? new ToastOptions();
    }

    private ToastMessage(Func<string, object> contentFactory, ToastOptions? options)
    {
        ContentFactory = contentFactory ?? throw new ArgumentNullException(nameof(contentFactory));
        Options = options?.Clone() ?? new ToastOptions();
    }

    /// <summary>
    /// Creates an unstyled toast that renders your own content. The factory receives the toast id, so the
    /// content can dismiss itself. A view model is shown through the data templates of the <see cref="Toaster"/>
    /// or the application.
    /// </summary>
    public static ToastMessage Custom(Func<string, object> contentFactory, ToastOptions? options = null)
        => new(contentFactory, options);

    /// <summary>The kind of toast.</summary>
    public ToastType Type { get; }

    /// <summary>The first line.</summary>
    public string? Title { get; }

    /// <summary>The secondary text under the title.</summary>
    public string? Description { get; }

    /// <summary>Builds custom content from the toast id, or <c>null</c> for a standard toast.</summary>
    public Func<string, object>? ContentFactory { get; }

    /// <summary>Per-toast settings.</summary>
    public ToastOptions Options { get; }
}
