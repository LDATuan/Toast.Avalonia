using System;

namespace ToastAvalonia;

/// <summary>Runs work on the UI thread. Swap it out in tests to run synchronously.</summary>
public interface IUiDispatcher
{
    /// <summary>Runs <paramref name="action"/> on the UI thread: inline when already there, queued otherwise.</summary>
    void Post(Action action);
}
