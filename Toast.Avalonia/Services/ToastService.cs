using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

namespace ToastAvalonia;

/// <summary>
/// The default toast hub: the producer side (<see cref="IToastService"/>) for view models and the consumer side
/// (<see cref="IToastStore"/>) for <see cref="Toaster"/>. Every change goes through the <see cref="IUiDispatcher"/>,
/// so callers may be on any thread while the store is only touched on the UI thread.
/// </summary>
public sealed class ToastService : IToastService, IToastStore
{
    private static readonly Lazy<ToastService> SharedInstance = new(() => new ToastService());

    private readonly IUiDispatcher _dispatcher;
    private readonly List<ToastEntry> _toasts = [];
    private int _lastId;

    /// <summary>Creates a hub that marshals onto Avalonia's UI thread.</summary>
    public ToastService() : this(AvaloniaUiDispatcher.Instance)
    {
    }

    /// <summary>Creates a hub that marshals through <paramref name="dispatcher"/>.</summary>
    public ToastService(IUiDispatcher dispatcher)
    {
        _dispatcher = dispatcher ?? throw new ArgumentNullException(nameof(dispatcher));
    }

    /// <summary>
    /// The process-wide hub. A <see cref="Toaster"/> without an explicit <see cref="Toaster.Store"/> listens to it,
    /// and <c>services.AddToasts()</c> registers it, so DI and XAML meet without any wiring.
    /// </summary>
    public static ToastService Shared => SharedInstance.Value;

    /// <inheritdoc />
    public IReadOnlyList<ToastEntry> Toasts => _toasts;

    /// <inheritdoc />
    public event EventHandler<ToastEntry>? Added;

    /// <inheritdoc />
    public event EventHandler<ToastDismissedEventArgs>? Dismissed;

    /// <inheritdoc />
    public string Show(ToastMessage message)
    {
        if (message is null) throw new ArgumentNullException(nameof(message));

        var id = message.Options.Id ?? NextId();
        _dispatcher.Post(() => ShowCore(id, message));
        return id;
    }

    /// <inheritdoc />
    public void Dismiss(string? id = null)
    {
        _dispatcher.Post(() =>
        {
            if (id is null)
                DismissAll();
            else
                DismissCore(id, ToastDismissReason.Programmatic);
        });
    }

    /// <inheritdoc />
    public void Dismiss(string id, ToastDismissReason reason)
    {
        if (id is null) throw new ArgumentNullException(nameof(id));
        _dispatcher.Post(() => DismissCore(id, reason));
    }

    private string NextId()
        => "toast-" + Interlocked.Increment(ref _lastId).ToString(CultureInfo.InvariantCulture);

    private void ShowCore(string id, ToastMessage message)
    {
        var existing = Find(id);
        if (existing is not null)
        {
            existing.Update(message);
            return;
        }

        var entry = new ToastEntry(id, message);
        _toasts.Add(entry);
        Added?.Invoke(this, entry);
    }

    private void DismissAll()
    {
        foreach (var entry in _toasts.ToArray())
            DismissCore(entry.Id, ToastDismissReason.Programmatic);
    }

    private void DismissCore(string id, ToastDismissReason reason)
    {
        var entry = Find(id);
        if (entry is null) return;

        _toasts.Remove(entry);
        Dismissed?.Invoke(this, new ToastDismissedEventArgs(entry, reason));

        if (reason == ToastDismissReason.AutoClose)
            entry.Options.OnAutoClose?.Invoke(id);
        else
            entry.Options.OnDismiss?.Invoke(id);
    }

    private ToastEntry? Find(string id) => _toasts.Find(t => t.Id == id);
}
