using System;
using System.Threading;

namespace ToastAvalonia;

public abstract class ToastComponentViewModelBase
{
    public Guid Id { get; } = Guid.NewGuid();
    public CancellationTokenSource DismissCancellationTokenSource { get; } = new();
    public Action? OnDismiss => null;
    public TimeSpan CloseDuration = TimeSpan.FromSeconds(4);
}