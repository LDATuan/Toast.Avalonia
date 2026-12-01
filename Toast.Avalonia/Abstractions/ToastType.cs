namespace ToastAvalonia;

/// <summary>The kind of a toast. It decides the icon and, with rich colors, the palette.</summary>
public enum ToastType
{
    /// <summary>A plain message without an icon.</summary>
    Default,
    /// <summary>A successful outcome.</summary>
    Success,
    /// <summary>Neutral information.</summary>
    Info,
    /// <summary>Something that needs attention.</summary>
    Warning,
    /// <summary>A failure.</summary>
    Error,
    /// <summary>Work in progress. Loading toasts never close on their own.</summary>
    Loading
}
