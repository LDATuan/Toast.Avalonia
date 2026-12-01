using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ToastAvalonia;
using ToastAvalonia.Internal;
using Xunit;

namespace Toast.Avalonia.Tests;

public class ToasterTests
{
    [AvaloniaFact]
    public void Shows_toasts_from_its_store_newest_in_front()
    {
        var (_, toaster, service) = Create();

        service.Show("first");
        var second = service.Show("second");
        Pump();

        var items = Items(toaster);
        Assert.Equal(2, items.Length);
        Assert.Equal(second, items.Single(i => i.Index == 0).Entry.Id);
    }

    [AvaloniaFact]
    public void Shows_toasts_that_arrived_before_it_was_attached()
    {
        var service = new ToastService();
        service.Show("early");

        var (_, toaster, _) = Create(store: service);

        Assert.Single(Items(toaster));
    }

    [AvaloniaFact]
    public void Collapsed_stack_scales_down_toasts_behind_the_front()
    {
        var (_, toaster, service) = Create();

        service.Show("a");
        service.Show("b");
        service.Show("c");
        Pump();

        var byIndex = Items(toaster).OrderBy(i => i.Index).ToArray();
        Assert.Equal(1, byIndex[0].State.Scale, 3);
        Assert.Equal(0.95, byIndex[1].State.Scale, 3);
        Assert.Equal(0.90, byIndex[2].State.Scale, 3);
        Assert.Equal(byIndex[0].NaturalHeight, byIndex[1].State.Height, 3);
    }

    [AvaloniaFact]
    public void Expand_lays_toasts_out_without_overlap()
    {
        var (_, toaster, service) = Create(t => t.Expand = true);

        service.Show("a");
        service.Show("b");
        Pump();

        var byIndex = Items(toaster).OrderBy(i => i.Index).ToArray();
        Assert.Equal(-(byIndex[0].NaturalHeight + toaster.Gap), byIndex[1].State.TranslateY, 3);
    }

    [AvaloniaFact]
    public void Dismissed_toast_animates_out_then_leaves_the_tree()
    {
        var (_, toaster, service) = Create();
        var id = service.Show("bye");
        Pump();

        service.Dismiss(id);
        Pump();

        var item = Assert.Single(Items(toaster));
        Assert.True(item.IsExiting);
        Assert.False(item.IsHitTestVisible);

        PumpUntil(() => Items(toaster).Length == 0);
    }

    [AvaloniaFact]
    public void Toasts_close_on_their_own_after_their_duration()
    {
        var autoClosed = false;
        var (_, toaster, service) = Create();

        service.Show("short", options: new ToastOptions
        {
            Duration = TimeSpan.FromMilliseconds(50),
            OnAutoClose = _ => autoClosed = true
        });
        Pump();

        PumpUntil(() => Items(toaster).Length == 0);
        Assert.True(autoClosed);
    }

    [AvaloniaFact]
    public void Loading_toasts_wait_until_they_are_updated()
    {
        var (_, toaster, service) = Create(t => t.Duration = TimeSpan.FromMilliseconds(30));

        var id = service.Loading("Uploading");
        Pump();
        RunFor(150);
        Assert.False(Assert.Single(Items(toaster)).IsExiting);

        service.Success("Uploaded", options: new ToastOptions { Id = id });
        Pump();

        var item = Assert.Single(Items(toaster));
        Assert.True(item.ViewModel.IsSuccess);
        Assert.Equal("Uploaded", item.ViewModel.Title);
        PumpUntil(() => Items(toaster).Length == 0);
    }

    [AvaloniaFact]
    public void Close_button_dismisses_with_its_reason()
    {
        var (_, toaster, service) = Create(t => t.CloseButton = true);
        ToastDismissReason? reason = null;
        ((IToastStore)service).Dismissed += (_, e) => reason = e.Reason;

        service.Show("closable");
        Pump();
        var item = Assert.Single(Items(toaster));
        Assert.True(item.ViewModel.ShowCloseButton);

        item.ViewModel.CloseCommand.Execute(null);
        Pump();

        Assert.Equal(ToastDismissReason.CloseButton, reason);
    }

    [AvaloniaFact]
    public void Loading_and_undismissible_toasts_have_no_close_button()
    {
        var (_, toaster, service) = Create(t => t.CloseButton = true);

        service.Loading("busy");
        service.Show("sticky", options: new ToastOptions { Dismissible = false });
        Pump();

        Assert.All(Items(toaster), item => Assert.False(item.ViewModel.ShowCloseButton));
    }

    [AvaloniaFact]
    public void Action_button_runs_and_dismisses()
    {
        var (_, toaster, service) = Create();
        var clicked = false;
        service.Show("Deleted", options: new ToastOptions { Action = new ToastAction("Undo", () => clicked = true) });
        Pump();

        Assert.Single(Items(toaster)).ViewModel.ActionCommand.Execute(null);
        Pump();

        Assert.True(clicked);
        Assert.Empty(((IToastStore)service).Toasts);
    }

    [AvaloniaFact]
    public void Action_can_keep_the_toast_open()
    {
        var (_, toaster, service) = Create();
        service.Show("Copied", options: new ToastOptions { Action = new ToastAction("Again") { DismissOnClick = false } });
        Pump();

        Assert.Single(Items(toaster)).ViewModel.ActionCommand.Execute(null);
        Pump();

        Assert.Single(((IToastStore)service).Toasts);
    }

    [AvaloniaFact]
    public void Rich_colors_follow_the_toaster_unless_the_toast_overrides_them()
    {
        var (_, toaster, service) = Create(t => t.RichColors = true);

        service.Success("rich");
        service.Success("plain", options: new ToastOptions { RichColors = false });
        Pump();

        var items = Items(toaster);
        Assert.True(items.Single(i => i.Entry.Title == "rich").ViewModel.UseRichColors);
        Assert.False(items.Single(i => i.Entry.Title == "plain").ViewModel.UseRichColors);
    }

    [AvaloniaFact]
    public void ToasterId_routes_toasts_to_the_matching_toaster()
    {
        var (_, toaster, service) = Create(t => t.ToasterId = "sidebar");

        service.Show("elsewhere");
        service.Show("here", options: new ToastOptions { ToasterId = "sidebar" });
        Pump();

        Assert.Equal("here", Assert.Single(Items(toaster)).Entry.Title);
    }

    [AvaloniaFact]
    public void Custom_content_is_hosted_as_is()
    {
        var (_, toaster, service) = Create();
        var content = new TextBlock { Text = "custom" };

        service.Custom(content);
        Pump();

        Assert.Same(toaster, content.FindAncestorOfType<Toaster>());
    }

    [AvaloniaFact]
    public void Custom_views_are_not_clipped_by_the_app_theme()
    {
        var (_, _, service) = Create();
        var view = new UserControl { Content = new Border() }; // Fluent clips UserControls by default

        service.Custom(view);
        Pump();

        Assert.False(view.ClipToBounds); // otherwise the card's shadow is cut into a pale rectangle
    }

    [AvaloniaFact]
    public void Custom_views_can_still_opt_into_clipping()
    {
        var (_, _, service) = Create();
        var view = new UserControl { ClipToBounds = true };

        service.Custom(view);
        Pump();

        Assert.True(view.ClipToBounds);
    }

    [AvaloniaFact]
    public void Detached_toaster_stops_listening()
    {
        var (window, toaster, service) = Create();
        service.Show("before");
        Pump();

        ((Grid)window.Content!).Children.Remove(toaster);
        service.Show("after");
        Pump();

        Assert.Empty(Items(toaster));
    }

    [AvaloniaFact]
    public void Calls_from_a_worker_thread_reach_the_ui_thread()
    {
        var (_, toaster, service) = Create();

        var worker = new Thread(() => service.Info("from a worker"));
        worker.Start();
        worker.Join();
        Pump();

        Assert.Single(Items(toaster));
    }

    [AvaloniaFact]
    public void Hovering_expands_the_stack_and_pauses_timers()
    {
        var (window, toaster, service) = Create(t => t.Duration = TimeSpan.FromMilliseconds(1000));
        service.Show("a");
        service.Show("b");
        Settle();

        window.MouseMove(OnFrontToast);
        Pump();

        Assert.True(toaster.IsPointerOver);
        var behind = Items(toaster).Single(i => i.Index == 1);
        Assert.Equal(1, behind.State.Scale, 3);
        Assert.True(behind.State.TranslateY < -toaster.Gap);

        // Past the 1s duration, but the pointer is still over the stack.
        RunFor(800);
        Assert.Equal(2, ((IToastStore)service).Toasts.Count);

        window.MouseMove(new Point(10, 10));
        Pump();
        PumpUntil(() => ((IToastStore)service).Toasts.Count == 0);
    }

    [AvaloniaFact]
    public void Dragging_a_toast_towards_the_edge_swipes_it_away()
    {
        var (window, toaster, service) = Create();
        ToastDismissReason? reason = null;
        ((IToastStore)service).Dismissed += (_, e) => reason = e.Reason;
        service.Show("swipe me");
        Settle();

        window.MouseDown(OnFrontToast, MouseButton.Left);
        window.MouseMove(OnFrontToast + new Vector(0, 30));
        window.MouseMove(OnFrontToast + new Vector(0, 70));
        window.MouseUp(OnFrontToast + new Vector(0, 70), MouseButton.Left);
        Pump();

        Assert.Equal(ToastDismissReason.Swipe, reason);
        PumpUntil(() => Items(toaster).Length == 0);
    }

    [AvaloniaFact]
    public void Dragging_the_wrong_way_snaps_back()
    {
        var (window, toaster, service) = Create();
        service.Show("stay");
        Settle();

        window.MouseDown(OnFrontToast, MouseButton.Left);
        window.MouseMove(OnFrontToast - new Vector(0, 120));
        window.MouseUp(OnFrontToast - new Vector(0, 120), MouseButton.Left);
        Pump();

        Assert.Single(((IToastStore)service).Toasts);
        Assert.False(Assert.Single(Items(toaster)).IsExiting);
    }

    // Window 800x600, bottom-right, 24px offset, 356px wide: the front card spans x 420–776 and ends at y 576.
    private static readonly Point OnFrontToast = new(600, 550);

    private static (Window Window, Toaster Toaster, ToastService Service) Create(
        Action<Toaster>? configure = null, ToastService? store = null)
    {
        var service = store ?? new ToastService();
        var toaster = new Toaster { Store = service };
        configure?.Invoke(toaster);

        var window = new Window { Width = 800, Height = 600, Content = new Grid { Children = { toaster } } };
        window.Show();
        Pump();
        return (window, toaster, service);
    }

    private static ToastItem[] Items(Toaster toaster) => toaster.GetVisualChildren().OfType<ToastItem>().ToArray();

    /// <summary>
    /// Runs the real dispatcher loop for a moment. The headless dispatcher only fires <see cref="DispatcherTimer"/>s
    /// (toast timers, exit delays, the render timer) from inside its loop, never from <c>RunJobs()</c>.
    /// </summary>
    private static void RunFor(int milliseconds)
    {
        using var stop = new CancellationTokenSource(milliseconds);
        Dispatcher.UIThread.MainLoop(stop.Token);
    }

    private static void Pump() => RunFor(20);

    /// <summary>Lets enter animations finish so toasts are where the pointer expects them.</summary>
    private static void Settle() => RunFor((int)ToastItem.AnimationDuration.TotalMilliseconds + 100);

    private static void PumpUntil(Func<bool> condition, int timeoutMs = 3000)
    {
        var clock = Stopwatch.StartNew();
        while (!condition())
        {
            if (clock.ElapsedMilliseconds > timeoutMs) throw new TimeoutException("Condition not met in time.");
            Pump();
        }
    }
}
