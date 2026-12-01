using System;
using System.Collections.Generic;

namespace ToastAvalonia.Internal;

/// <summary>
/// Pure stacking math, modelled on Sonner. Index 0 is the front (newest) toast; <c>lift</c> is -1 when the stack
/// grows up from the bottom edge and +1 when it grows down from the top edge.
/// </summary>
internal static class ToastStackLayout
{
    public const double ScaleStep = 0.05;
    public const double CollapsedExitShift = 0.4;

    public static ToastVisualState[] Arrange(IReadOnlyList<double> heights, bool expanded, int lift, double gap, int visibleToasts)
    {
        if (heights is null) throw new ArgumentNullException(nameof(heights));

        var states = new ToastVisualState[heights.Count];
        if (heights.Count == 0) return states;

        var visible = Math.Max(1, visibleToasts);
        var frontHeight = heights[0];
        var offset = 0d;

        for (var i = 0; i < heights.Count; i++)
        {
            var opacity = i < visible ? 1d : 0d;

            if (expanded)
            {
                states[i] = new ToastVisualState(lift * offset, 1, heights[i], 1, opacity, offset);
            }
            else if (i == 0)
            {
                states[i] = new ToastVisualState(0, 1, frontHeight, 1, 1, offset);
            }
            else
            {
                // Toasts past the visible limit stay parked at the last visible depth while they are hidden.
                var depth = Math.Min(i, visible);
                states[i] = new ToastVisualState(lift * gap * depth, 1 - ScaleStep * depth, frontHeight, 0, opacity, offset);
            }

            offset += heights[i] + gap;
        }

        return states;
    }

    /// <summary>A new toast starts one full height beyond the edge, transparent, and slides in.</summary>
    public static ToastVisualState Enter(double height, int lift)
        => new(-lift * height, 1, height, 1, 0);

    /// <summary>Where a toast goes when it is dismissed, from where it was when the stack last settled.</summary>
    public static ToastVisualState Exit(ToastVisualState last, int index, double height, bool expanded, int lift)
    {
        if (index == 0)
            return new ToastVisualState(-lift * height, last.Scale, last.Height, last.ContentOpacity, 0, last.Offset);

        if (expanded)
            return new ToastVisualState(lift * last.Offset - lift * height, last.Scale, last.Height, last.ContentOpacity, 0, last.Offset);

        return new ToastVisualState(CollapsedExitShift * last.Height, last.Scale, last.Height, last.ContentOpacity, 0, last.Offset);
    }
}
