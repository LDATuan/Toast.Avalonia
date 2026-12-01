namespace ToastAvalonia;

/// <summary>
/// Shows and dismisses toasts. Inject this into view models; it is safe to call from any thread.
/// The convenience methods (<c>Success</c>, <c>Error</c>, <c>Promise</c>…) are extension methods in
/// <see cref="ToastServiceExtensions"/>, so a test double only has two members to implement.
/// </summary>
public interface IToastService
{
    /// <summary>Shows a toast, or updates the live toast that has the same <see cref="ToastOptions.Id"/>.</summary>
    /// <returns>The toast id, usable with <see cref="Dismiss"/> or to update the toast later.</returns>
    string Show(ToastMessage message);

    /// <summary>Dismisses one toast, or every toast when <paramref name="id"/> is <c>null</c>.</summary>
    void Dismiss(string? id = null);
}
