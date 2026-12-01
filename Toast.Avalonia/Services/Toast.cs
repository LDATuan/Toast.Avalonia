using System;
using System.Threading.Tasks;

namespace ToastAvalonia;

/// <summary>
/// A static shortcut to <see cref="ToastService.Shared"/>, for code-behind and quick scripts.
/// Prefer injecting <see cref="IToastService"/> in view models: it can be replaced in tests.
/// </summary>
public static class Toast
{
    private static IToastService Service => ToastService.Shared;

    /// <inheritdoc cref="ToastServiceExtensions.Show(IToastService, string, string?, ToastOptions?)"/>
    public static string Show(string title, string? description = null, ToastOptions? options = null)
        => Service.Show(title, description, options);

    /// <inheritdoc cref="ToastServiceExtensions.Success"/>
    public static string Success(string title, string? description = null, ToastOptions? options = null)
        => Service.Success(title, description, options);

    /// <inheritdoc cref="ToastServiceExtensions.Info"/>
    public static string Info(string title, string? description = null, ToastOptions? options = null)
        => Service.Info(title, description, options);

    /// <inheritdoc cref="ToastServiceExtensions.Warning"/>
    public static string Warning(string title, string? description = null, ToastOptions? options = null)
        => Service.Warning(title, description, options);

    /// <inheritdoc cref="ToastServiceExtensions.Error"/>
    public static string Error(string title, string? description = null, ToastOptions? options = null)
        => Service.Error(title, description, options);

    /// <inheritdoc cref="ToastServiceExtensions.Loading"/>
    public static string Loading(string title, string? description = null, ToastOptions? options = null)
        => Service.Loading(title, description, options);

    /// <inheritdoc cref="ToastServiceExtensions.Custom(IToastService, object, ToastOptions?)"/>
    public static string Custom(object content, ToastOptions? options = null)
        => Service.Custom(content, options);

    /// <inheritdoc cref="ToastServiceExtensions.Custom(IToastService, Func{string, object}, ToastOptions?)"/>
    public static string Custom(Func<string, object> contentFactory, ToastOptions? options = null)
        => Service.Custom(contentFactory, options);

    /// <inheritdoc cref="ToastServiceExtensions.Promise{T}"/>
    public static Task<T> Promise<T>(Task<T> task, string loading, Func<T, string> success, Func<Exception, string> error, ToastOptions? options = null)
        => Service.Promise(task, loading, success, error, options);

    /// <inheritdoc cref="ToastServiceExtensions.Promise(IToastService, Task, string, string, Func{Exception, string}, ToastOptions?)"/>
    public static Task Promise(Task task, string loading, string success, Func<Exception, string> error, ToastOptions? options = null)
        => Service.Promise(task, loading, success, error, options);

    /// <inheritdoc cref="IToastService.Dismiss"/>
    public static void Dismiss(string? id = null) => Service.Dismiss(id);
}
