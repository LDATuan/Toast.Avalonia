namespace ToastAvalonia.Internal;

/// <summary>What a <see cref="ToastItem"/> needs from the control that hosts it.</summary>
internal interface IToastItemHost
{
    double Gap { get; }

    ToastPosition Position { get; }

    void RequestDismiss(ToastItem item, ToastDismissReason reason);

    void OnItemMeasured(ToastItem item);

    void OnItemUpdated(ToastItem item);

    void OnItemExited(ToastItem item);

    void OnSwipeChanged(bool isSwiping);
}
