using ToastAvalonia.Internal;
using Xunit;

namespace Toast.Avalonia.Tests;

public class ToastStackLayoutTests
{
    private const int GrowsUp = -1;
    private const double Gap = 14;

    [Fact]
    public void Empty_stack_has_no_states()
    {
        Assert.Empty(ToastStackLayout.Arrange([], expanded: false, GrowsUp, Gap, 3));
    }

    [Fact]
    public void Collapsed_stack_tucks_toasts_behind_the_front_one()
    {
        var states = ToastStackLayout.Arrange([60, 80, 70], expanded: false, GrowsUp, Gap, 3);

        Assert.Equal(new ToastVisualState(0, 1, 60, 1, 1, 0), states[0]);

        // Behind toasts peek out by one gap per step, shrink, take the front height and hide their text.
        Assert.Equal(-14, states[1].TranslateY, 3);
        Assert.Equal(0.95, states[1].Scale, 3);
        Assert.Equal(60, states[1].Height, 3);
        Assert.Equal(0, states[1].ContentOpacity, 3);
        Assert.Equal(-28, states[2].TranslateY, 3);
        Assert.Equal(0.90, states[2].Scale, 3);
    }

    [Fact]
    public void Expanded_stack_lays_toasts_out_end_to_end()
    {
        var states = ToastStackLayout.Arrange([60, 80, 70], expanded: true, GrowsUp, Gap, 3);

        Assert.Equal(0, states[0].TranslateY, 3);
        Assert.Equal(-(60 + 14), states[1].TranslateY, 3);
        Assert.Equal(-(60 + 14 + 80 + 14), states[2].TranslateY, 3);
        Assert.All(states, s => Assert.Equal(1, s.Scale, 3));
        Assert.Equal(80, states[1].Height, 3);
    }

    [Fact]
    public void Top_stack_grows_downwards()
    {
        var states = ToastStackLayout.Arrange([60, 60], expanded: true, lift: 1, Gap, 3);

        Assert.Equal(74, states[1].TranslateY, 3);
    }

    [Fact]
    public void Toasts_past_the_visible_limit_are_hidden_without_flipping()
    {
        var heights = new double[30];
        for (var i = 0; i < heights.Length; i++) heights[i] = 60;

        var states = ToastStackLayout.Arrange(heights, expanded: false, GrowsUp, Gap, 3);

        Assert.Equal(1, states[2].Opacity, 3);
        Assert.Equal(0, states[3].Opacity, 3);
        Assert.All(states, s => Assert.True(s.Scale > 0));
    }

    [Fact]
    public void New_toast_enters_from_beyond_the_edge()
    {
        var enter = ToastStackLayout.Enter(60, GrowsUp);

        Assert.Equal(60, enter.TranslateY, 3);
        Assert.Equal(0, enter.Opacity, 3);
    }

    [Fact]
    public void Front_toast_exits_towards_the_edge()
    {
        var last = new ToastVisualState(0, 1, 60, 1, 1);

        var exit = ToastStackLayout.Exit(last, index: 0, height: 60, expanded: false, GrowsUp);

        Assert.Equal(60, exit.TranslateY, 3);
        Assert.Equal(0, exit.Opacity, 3);
    }

    [Fact]
    public void Expanded_toast_exits_from_its_own_offset()
    {
        var last = new ToastVisualState(-74, 1, 60, 1, 1, offset: 74);

        var exit = ToastStackLayout.Exit(last, index: 1, height: 60, expanded: true, GrowsUp);

        Assert.Equal(-74 + 60, exit.TranslateY, 3);
    }
}
