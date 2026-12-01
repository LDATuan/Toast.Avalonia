using System;
using System.Diagnostics;
using System.Threading;
using Avalonia.Threading;

namespace ToastAvalonia.Internal;

/// <summary>A one-shot countdown that can be paused and resumed without losing the time already spent.</summary>
internal sealed class PausableTimer : IDisposable
{
    private static readonly TimeSpan MaxInterval = TimeSpan.FromMilliseconds(int.MaxValue);

    private readonly Action _elapsed;
    private readonly Stopwatch _running = new();
    private DispatcherTimer? _timer;
    private TimeSpan _remaining = Timeout.InfiniteTimeSpan;
    private bool _paused = true;
    private bool _disposed;

    public PausableTimer(Action elapsed)
    {
        _elapsed = elapsed ?? throw new ArgumentNullException(nameof(elapsed));
    }

    public bool IsPaused
    {
        get => _paused;
        set
        {
            if (_paused == value) return;
            _paused = value;
            if (value) Suspend();
            else Start();
        }
    }

    /// <summary>Starts over with a full <paramref name="duration"/>.</summary>
    public void Reset(TimeSpan duration)
    {
        Stop();
        _remaining = duration;
        if (!_paused) Start();
    }

    public void Dispose()
    {
        _disposed = true;
        Stop();
    }

    private static bool IsInfinite(TimeSpan duration)
        => duration == Timeout.InfiniteTimeSpan || duration >= MaxInterval;

    private void Start()
    {
        if (_disposed || _timer is not null || IsInfinite(_remaining)) return;

        if (_remaining <= TimeSpan.Zero)
        {
            Fire();
            return;
        }

        _timer = new DispatcherTimer { Interval = _remaining };
        _timer.Tick += OnTick;
        _running.Restart();
        _timer.Start();
    }

    private void Suspend()
    {
        if (_timer is null) return;
        _remaining -= _running.Elapsed;
        Stop();
    }

    private void Stop()
    {
        if (_timer is null) return;
        _timer.Stop();
        _timer.Tick -= OnTick;
        _timer = null;
        _running.Reset();
    }

    private void OnTick(object? sender, EventArgs e) => Fire();

    private void Fire()
    {
        Stop();
        _remaining = Timeout.InfiniteTimeSpan;
        _elapsed();
    }
}
