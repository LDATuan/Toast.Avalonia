using System;
using Avalonia.Threading;

namespace ToastAvalonia;

/// <summary>The default <see cref="IUiDispatcher"/>, backed by Avalonia's UI thread dispatcher.</summary>
public sealed class AvaloniaUiDispatcher : IUiDispatcher
{
    private AvaloniaUiDispatcher()
    {
    }

    /// <summary>The single instance.</summary>
    public static AvaloniaUiDispatcher Instance { get; } = new();

    /// <inheritdoc />
    public void Post(Action action)
    {
        if (action is null) throw new ArgumentNullException(nameof(action));

        if (Dispatcher.UIThread.CheckAccess())
            action();
        else
            Dispatcher.UIThread.Post(action);
    }
}
