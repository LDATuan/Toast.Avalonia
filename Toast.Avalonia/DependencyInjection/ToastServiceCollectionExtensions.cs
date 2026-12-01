using System;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ToastAvalonia;

// ReSharper disable once CheckNamespace — extension methods for IServiceCollection live in its namespace by convention.
namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Registers Toast.Avalonia with a dependency injection container.</summary>
public static class ToastServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IToastService"/> and <see cref="IToastStore"/> as singletons backed by
    /// <see cref="ToastService.Shared"/>, the same hub a <see cref="Toaster"/> listens to by default.
    /// </summary>
    public static IServiceCollection AddToasts(this IServiceCollection services)
    {
        if (services is null) throw new ArgumentNullException(nameof(services));

        services.TryAddSingleton(ToastService.Shared);
        services.TryAddSingleton<IToastService>(sp => sp.GetRequiredService<ToastService>());
        services.TryAddSingleton<IToastStore>(sp => sp.GetRequiredService<ToastService>());
        return services;
    }
}
