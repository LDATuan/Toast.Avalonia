namespace ToastAvalonia;

/// <summary>Why a toast left the screen.</summary>
public enum ToastDismissReason
{
    /// <summary>Code called <see cref="IToastService.Dismiss"/>.</summary>
    Programmatic,
    /// <summary>Its timer ran out.</summary>
    AutoClose,
    /// <summary>The user clicked the close button.</summary>
    CloseButton,
    /// <summary>The user swiped it away.</summary>
    Swipe,
    /// <summary>The user clicked its action button.</summary>
    Action,
    /// <summary>The user clicked its cancel button.</summary>
    Cancel
}
