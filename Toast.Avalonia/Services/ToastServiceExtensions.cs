using System;
using System.Threading.Tasks;

namespace ToastAvalonia;

/// <summary>Sonner-style helpers built only on <see cref="IToastService.Show"/>, so every implementation gets them.</summary>
public static class ToastServiceExtensions
{
    /// <summary>Shows a plain toast.</summary>
    public static string Show(this IToastService service, string title, string? description = null, ToastOptions? options = null)
        => Show(service, ToastType.Default, title, description, options);

    /// <summary>Shows a success toast.</summary>
    public static string Success(this IToastService service, string title, string? description = null, ToastOptions? options = null)
        => Show(service, ToastType.Success, title, description, options);

    /// <summary>Shows an info toast.</summary>
    public static string Info(this IToastService service, string title, string? description = null, ToastOptions? options = null)
        => Show(service, ToastType.Info, title, description, options);

    /// <summary>Shows a warning toast.</summary>
    public static string Warning(this IToastService service, string title, string? description = null, ToastOptions? options = null)
        => Show(service, ToastType.Warning, title, description, options);

    /// <summary>Shows an error toast.</summary>
    public static string Error(this IToastService service, string title, string? description = null, ToastOptions? options = null)
        => Show(service, ToastType.Error, title, description, options);

    /// <summary>Shows a loading toast. It stays until it is dismissed or updated through its id.</summary>
    public static string Loading(this IToastService service, string title, string? description = null, ToastOptions? options = null)
        => Show(service, ToastType.Loading, title, description, options);

    /// <summary>Shows an unstyled toast with your own content.</summary>
    public static string Custom(this IToastService service, object content, ToastOptions? options = null)
    {
        if (content is null) throw new ArgumentNullException(nameof(content));
        return Custom(service, _ => content, options);
    }

    /// <summary>Shows an unstyled toast whose content is built from the toast id.</summary>
    public static string Custom(this IToastService service, Func<string, object> contentFactory, ToastOptions? options = null)
    {
        if (service is null) throw new ArgumentNullException(nameof(service));
        return service.Show(ToastMessage.Custom(contentFactory, options));
    }

    /// <summary>
    /// Shows a loading toast while <paramref name="task"/> runs, then turns it into a success or error toast.
    /// Returns <paramref name="task"/> itself, so awaiting the result still observes its outcome.
    /// </summary>
    public static Task<T> Promise<T>(
        this IToastService service,
        Task<T> task,
        string loading,
        Func<T, string> success,
        Func<Exception, string> error,
        ToastOptions? options = null)
    {
        if (task is null) throw new ArgumentNullException(nameof(task));
        if (success is null) throw new ArgumentNullException(nameof(success));
        if (error is null) throw new ArgumentNullException(nameof(error));

        var toastOptions = StartPromise(service, loading, options);
        _ = SettleAsync();
        return task;

        async Task SettleAsync()
        {
            try
            {
                var result = await task.ConfigureAwait(false);
                service.Success(success(result), options: toastOptions);
            }
            catch (Exception ex)
            {
                service.Error(error(ex), options: toastOptions);
            }
        }
    }

    /// <summary>
    /// Shows a loading toast while <paramref name="task"/> runs, then turns it into a success or error toast.
    /// Returns <paramref name="task"/> itself.
    /// </summary>
    public static Task Promise(
        this IToastService service,
        Task task,
        string loading,
        string success,
        Func<Exception, string> error,
        ToastOptions? options = null)
    {
        if (task is null) throw new ArgumentNullException(nameof(task));
        if (success is null) throw new ArgumentNullException(nameof(success));
        if (error is null) throw new ArgumentNullException(nameof(error));

        var toastOptions = StartPromise(service, loading, options);
        _ = SettleAsync();
        return task;

        async Task SettleAsync()
        {
            try
            {
                await task.ConfigureAwait(false);
                service.Success(success, options: toastOptions);
            }
            catch (Exception ex)
            {
                service.Error(error(ex), options: toastOptions);
            }
        }
    }

    private static ToastOptions StartPromise(IToastService service, string loading, ToastOptions? options)
    {
        var toastOptions = options?.Clone() ?? new ToastOptions();
        toastOptions.Id = service.Loading(loading, options: toastOptions);
        return toastOptions;
    }

    private static string Show(IToastService service, ToastType type, string title, string? description, ToastOptions? options)
    {
        if (service is null) throw new ArgumentNullException(nameof(service));
        return service.Show(new ToastMessage(type, title, description, options));
    }
}
