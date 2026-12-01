using Microsoft.Extensions.DependencyInjection;
using ToastAvalonia;
using Xunit;

namespace Toast.Avalonia.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddToasts_registers_the_shared_hub_for_both_sides()
    {
        using var provider = new ServiceCollection().AddToasts().BuildServiceProvider();

        var service = provider.GetRequiredService<IToastService>();
        var store = provider.GetRequiredService<IToastStore>();

        Assert.Same(ToastService.Shared, service);
        Assert.Same(service, store);
    }

    [Fact]
    public void AddToasts_keeps_an_existing_registration()
    {
        var custom = new RecordingToastService();
        using var provider = new ServiceCollection()
            .AddSingleton<IToastService>(custom)
            .AddToasts()
            .BuildServiceProvider();

        Assert.Same(custom, provider.GetRequiredService<IToastService>());
    }
}
