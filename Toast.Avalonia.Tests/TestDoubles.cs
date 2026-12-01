using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using ToastAvalonia;

namespace Toast.Avalonia.Tests;

/// <summary>Runs work inline, as if every caller were already on the UI thread.</summary>
internal sealed class InlineDispatcher : IUiDispatcher
{
    public void Post(Action action) => action();
}

/// <summary>Queues work until <see cref="Flush"/>, to prove nothing touches the store off the UI thread.</summary>
internal sealed class QueuedDispatcher : IUiDispatcher
{
    private readonly Queue<Action> _queue = new();

    public int Pending => _queue.Count;

    public void Post(Action action) => _queue.Enqueue(action);

    public void Flush()
    {
        while (_queue.Count > 0) _queue.Dequeue()();
    }
}

/// <summary>Records what a view model asked for, the way a test double of <see cref="IToastService"/> would.</summary>
internal sealed class RecordingToastService : IToastService
{
    private int _lastId;

    public ConcurrentQueue<ToastMessage> Shown { get; } = new();

    public ConcurrentQueue<string?> Dismissed { get; } = new();

    public string Show(ToastMessage message)
    {
        Shown.Enqueue(message);
        return message.Options.Id ?? "id-" + Interlocked.Increment(ref _lastId);
    }

    public void Dismiss(string? id = null) => Dismissed.Enqueue(id);

    public void WaitForShown(int count, TimeSpan? timeout = null)
    {
        var deadline = DateTime.UtcNow + (timeout ?? TimeSpan.FromSeconds(5));
        while (Shown.Count < count)
        {
            if (DateTime.UtcNow > deadline) throw new TimeoutException($"Expected {count} toasts, got {Shown.Count}.");
            Thread.Sleep(5);
        }
    }
}
