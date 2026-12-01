using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.VisualTree;
using Toast.Avalonia.Demo.ViewModels;
using Toast.Avalonia.Demo.Views;
using Toast.Avalonia.DocsCapture;
using ToastAvalonia;

AppBuilder.Configure<CaptureApp>()
    .UseSkia()
    .WithInterFont()
    .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
    .SetupWithoutStarting();

var outDir = Path.GetFullPath(args.Length > 0 ? args[0] : "docs/media");
var what = args.Length > 1 ? args[1] : "all";
Directory.CreateDirectory(outDir);
IToastService toasts = ToastService.Shared;

if (what is "all" or "screenshots") Screenshots();
if (what is "all" or "video") Video();
return;

(Stage Stage, MainWindowViewModel Vm, Toaster Toaster) Open(double scale)
{
    var vm = new MainWindowViewModel(toasts);
    var window = new MainWindow();
    var content = (Control)window.Content!;
    window.Content = null; // reuse the demo's real UI inside the framed stage
    content.DataContext = vm;

    var stage = new Stage(content, scale);
    var toaster = stage.Find<Toaster>();
    return (stage, vm, toaster);
}

void Reset(Stage stage, MainWindowViewModel vm, Toaster toaster)
{
    toasts.Dismiss();
    stage.Wait(450);
    vm.Expand = vm.RichColors = vm.CloseButton = false;
    vm.Position = ToastPosition.BottomRight;
    toaster.Duration = TimeSpan.FromMinutes(5);
    stage.ApplyTheme(ThemeVariant.Light);
}

void Screenshots()
{
    Console.WriteLine("Screenshots:");
    var (stage, vm, toaster) = Open(scale: 2);
    string Path(string name) => System.IO.Path.Combine(outDir, name + ".png");

    Reset(stage, vm, toaster);
    toasts.Show("Event has been created", "Sunday, December 03, 2023 at 9:00 AM");
    toasts.Info("Be at the area 10 minutes before the event time");
    toasts.Success("Event has been created", "Monday, January 3rd at 6:00pm",
        new ToastOptions { Action = new ToastAction("Undo") });
    stage.Screenshot(Path("hero"));

    Reset(stage, vm, toaster);
    vm.Expand = true;
    toasts.Show("Event has been created", "Sunday, December 03, 2023 at 9:00 AM");
    toasts.Success("Profile updated");
    toasts.Info("Be at the area 10 minutes before the event time");
    stage.Screenshot(Path("expanded"));

    Reset(stage, vm, toaster);
    vm.Expand = vm.RichColors = true;
    toasts.Info("Be at the area 10 minutes before the event time");
    toasts.Warning("Event start time cannot be earlier than 8am");
    toasts.Error("Event has not been created", "Please try again later.");
    toasts.Success("Event has been created");
    toaster.VisibleToasts = 4;
    stage.Screenshot(Path("rich-colors"));
    toaster.VisibleToasts = 3;

    Reset(stage, vm, toaster);
    vm.Expand = true;
    toasts.Info("Be at the area 10 minutes before the event time");
    toasts.Warning("Event start time cannot be earlier than 8am");
    toasts.Error("Event has not been created", "Please try again later.");
    toasts.Success("Event has been created");
    toaster.VisibleToasts = 4;
    stage.Screenshot(Path("types"));
    toaster.VisibleToasts = 3;

    Reset(stage, vm, toaster);
    toasts.Show("Event has been deleted", "Sunday, December 03, 2023 at 9:00 AM", new ToastOptions
    {
        Action = new ToastAction("Undo"),
        Cancel = new ToastAction("Close")
    });
    stage.Screenshot(Path("action"));

    Reset(stage, vm, toaster);
    vm.Expand = true;
    toasts.Success("Saved 24 attendees");
    toasts.Loading("Saving event…", "This can take a few seconds");
    stage.Screenshot(Path("promise"));

    Reset(stage, vm, toaster);
    vm.Expand = vm.CloseButton = true;
    toasts.Show("Event has been created", "Sunday, December 03, 2023 at 9:00 AM");
    toasts.Success("Profile updated");
    stage.Screenshot(Path("close-button"));

    Reset(stage, vm, toaster);
    toasts.Custom(id => new CustomToastViewModel(id, toasts, "Deployment started", "Production · 21:20:41", "🛠️"));
    toasts.Custom(id => new CustomToastViewModel(id, toasts, "Tests passed", "312 tests · 41s", "✅"));
    toasts.Custom(id => new CustomToastViewModel(id, toasts, "Deployment complete", "Production · 21:23:03", "🚀"));
    stage.Screenshot(Path("custom"));

    Reset(stage, vm, toaster);
    vm.Position = ToastPosition.TopCenter;
    toasts.Show("Event has been created", "Sunday, December 03, 2023 at 9:00 AM");
    toasts.Info("Be at the area 10 minutes before the event time");
    toasts.Success("Event has been created", "Monday, January 3rd at 6:00pm");
    stage.Screenshot(Path("top-center"));

    Reset(stage, vm, toaster);
    stage.ApplyTheme(ThemeVariant.Dark);
    vm.Expand = vm.RichColors = vm.CloseButton = true;
    toasts.Show("Event has been created", "Sunday, December 03, 2023 at 9:00 AM");
    toasts.Error("Event has not been created", "Please try again later.");
    toasts.Loading("Uploading 3 files…");
    stage.Screenshot(Path("dark"));

    Reset(stage, vm, toaster);
}

void Video()
{
    Console.WriteLine("Video:");
    var (stage, vm, toaster) = Open(scale: 1.5);
    Reset(stage, vm, toaster);
    toaster.Duration = TimeSpan.FromSeconds(12);
    stage.CursorVisible = true;

    var mp4 = System.IO.Path.Combine(outDir, "demo.mp4");
    using (var recorder = new VideoRecorder(mp4, stage.PixelWidth, stage.PixelHeight, stage.TopLevel.CaptureRenderedFrame()!.Format!.Value))
    {
        stage.OnFrame = recorder.Capture;
        Tour(stage);
        stage.OnFrame = null;
    }
    Console.WriteLine("  demo.mp4");

    // A short loop of the first part for the README.
    Ffmpeg("-y", "-loglevel", "error", "-t", "17", "-i", mp4,
        "-vf", "fps=24,scale=996:-1:flags=lanczos,split[a][b];[a]palettegen=stats_mode=diff[p];[b][p]paletteuse=dither=sierra2_4a:diff_mode=rectangle",
        System.IO.Path.Combine(outDir, "demo.gif"));
    Console.WriteLine("  demo.gif");

    Reset(stage, vm, toaster);
}

void Tour(Stage stage)
{
    TextBlock Title(string text) => stage.Find<TextBlock>(t => t.Text == text && t.IsEffectivelyVisible);
    CheckBox Check(string text) => stage.Find<CheckBox>(c => Equals(c.Content, text));

    stage.Caption("Sonner-style toasts for Avalonia");
    stage.Wait(1600);

    stage.Caption("Show a toast");
    stage.Click(stage.Button("Default"));
    stage.Wait(700);
    stage.Click(stage.Button("Description"), 400);
    stage.Wait(700);

    stage.Caption("Success, info, warning, error");
    foreach (var name in new[] { "Success", "Info", "Warning", "Error" })
    {
        stage.Click(stage.Button(name), 380);
        stage.Wait(380);
    }
    stage.Wait(500);

    stage.Caption("Hover to expand · timers pause");
    stage.MoveTo(stage.Center(Title("Event has not been created")), 800);
    stage.Wait(2200);

    stage.Caption("Swipe to dismiss");
    var front = stage.Center(Title("Event has not been created"));
    stage.Drag(front, new Point(front.X + 10, front.Y + 140), 300, 320);
    stage.Wait(900);

    stage.MoveTo(stage.Center(stage.Button("Action")), 700);
    stage.Wait(900);

    stage.Caption("Rich colors");
    stage.Click(Check("Rich colors"));
    stage.Click(stage.Button("Success"), 450);
    stage.Wait(300);
    stage.Click(stage.Button("Error"), 380);
    stage.Wait(1200);

    stage.Caption("Actions");
    stage.Click(stage.Button("Action"), 500);
    stage.Wait(800);
    stage.Click(stage.Button("Undo"), 900);
    stage.Wait(1300);

    stage.Caption("Promise: loading → success");
    stage.Click(stage.Button("Promise"), 900);
    stage.Wait(3000);

    stage.Caption("…or error");
    stage.Click(stage.Button("Promise"), 300);
    stage.Wait(3000);

    stage.Caption("Close button");
    stage.Click(Check("Close button"), 700);
    stage.Click(stage.Button("Info"), 600);
    stage.Wait(600);
    var info = Title("Be at the area 10 minutes before the event time");
    var close = info.GetVisualAncestors().OfType<UserControl>().First()
        .GetVisualDescendants().OfType<Button>().First(b => b.Classes.Contains("toast-close"));
    stage.MoveTo(stage.Center(info), 900);
    stage.Wait(500);
    stage.Click(close, 500);
    stage.Wait(900);

    stage.Caption("Custom content");
    stage.Click(stage.Button("Custom"), 900);
    stage.Wait(1500);
    stage.Click(stage.Button("Got it"), 900);
    stage.Wait(1000);

    stage.Caption("Dismiss all");
    stage.Click(stage.Button("Dismiss all"), 900);
    stage.Wait(1300);

    stage.Caption(null);
    stage.MoveTo(stage.Center(stage.Button("Promise"), 0, 60), 700);
    stage.Wait(800);
}

static void Ffmpeg(params string[] arguments)
{
    var info = new ProcessStartInfo("ffmpeg") { UseShellExecute = false };
    foreach (var argument in arguments) info.ArgumentList.Add(argument);
    using var process = Process.Start(info)!;
    process.WaitForExit();
    if (process.ExitCode != 0) throw new InvalidOperationException($"ffmpeg exited with code {process.ExitCode}.");
}

internal sealed class CaptureApp : Application
{
    public override void Initialize() => Styles.Add(new FluentTheme());
}
