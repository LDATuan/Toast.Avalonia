using Avalonia;
using Avalonia.Headless;
using Avalonia.Themes.Fluent;
using Toast.Avalonia.Tests;

[assembly: AvaloniaTestApplication(typeof(TestApp))]

namespace Toast.Avalonia.Tests;

public sealed class TestApp : Application
{
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<TestApp>().UseHeadless(new AvaloniaHeadlessPlatformOptions());

    public override void Initialize() => Styles.Add(new FluentTheme());
}
