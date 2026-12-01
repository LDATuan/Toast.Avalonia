using System;
using Avalonia;
using ToastAvalonia;
using ToastAvalonia.Internal;
using Xunit;

namespace Toast.Avalonia.Tests;

public class SwipeTrackerTests
{
    [Fact]
    public void Swiping_towards_the_edge_far_enough_dismisses()
    {
        var tracker = Begin(ToastPosition.BottomRight);

        Assert.Equal(new Vector(0, 50), tracker.Move(new Point(100, 150)));
        var result = tracker.End(new Point(100, 150), 1000);

        Assert.True(result.Dismiss);
        Assert.Equal(new Vector(0, 1), result.Direction);
    }

    [Fact]
    public void Swiping_towards_the_corner_dismisses_sideways()
    {
        var tracker = Begin(ToastPosition.TopLeft);

        tracker.Move(new Point(40, 100));
        var result = tracker.End(new Point(40, 100), 1000);

        Assert.True(result.Dismiss);
        Assert.Equal(new Vector(-1, 0), result.Direction);
    }

    [Fact]
    public void Swiping_away_from_the_edge_is_rubber_banded_and_never_dismisses()
    {
        var tracker = Begin(ToastPosition.BottomRight);

        var offset = tracker.Move(new Point(100, 0));
        var result = tracker.End(new Point(100, 0), 10);

        Assert.InRange(Math.Abs(offset.Y), 1, 30);
        Assert.False(result.Dismiss);
    }

    [Fact]
    public void Centered_toasts_do_not_swipe_sideways()
    {
        var tracker = Begin(ToastPosition.BottomCenter);

        tracker.Move(new Point(200, 100));
        Assert.False(tracker.End(new Point(200, 100), 1000).Dismiss);
    }

    [Fact]
    public void A_short_fast_flick_dismisses()
    {
        var tracker = Begin(ToastPosition.BottomRight);

        tracker.Move(new Point(100, 120));
        Assert.True(tracker.End(new Point(100, 120), 50).Dismiss);
    }

    [Fact]
    public void A_click_is_not_a_swipe()
    {
        var tracker = Begin(ToastPosition.BottomRight);

        Assert.Equal(default, tracker.Move(new Point(101, 100)));
        Assert.False(tracker.End(new Point(101, 100), 5).Dismiss);
    }

    private static SwipeTracker Begin(ToastPosition position)
    {
        var tracker = new SwipeTracker(position);
        tracker.Begin(new Point(100, 100), 0);
        return tracker;
    }
}
