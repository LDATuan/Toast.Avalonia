using System;
using Avalonia;

namespace ToastAvalonia.Internal;

internal readonly struct SwipeResult
{
    public SwipeResult(bool dismiss, Vector direction)
    {
        Dismiss = dismiss;
        Direction = direction;
    }

    public static SwipeResult None => default;

    public bool Dismiss { get; }

    /// <summary>A unit vector along the axis the toast was swiped on.</summary>
    public Vector Direction { get; }
}

/// <summary>
/// Turns pointer movement into a swipe offset and a dismiss decision. A toast swipes towards the edge it sits on
/// (down at the bottom, up at the top) and sideways towards its corner; any other direction is rubber-banded.
/// </summary>
internal sealed class SwipeTracker
{
    public const double DismissDistance = 45;
    public const double DismissVelocity = 0.11; // px per ms
    public const double MinFlickDistance = 10;
    private const double AxisLockDistance = 2;

    private readonly int _allowedX;
    private readonly int _allowedY;
    private Point _start;
    private long _startMs;
    private Axis _axis;

    public SwipeTracker(ToastPosition position)
    {
        _allowedY = position.IsTop() ? -1 : 1;
        _allowedX = position.Horizontal() switch
        {
            Avalonia.Layout.HorizontalAlignment.Left => -1,
            Avalonia.Layout.HorizontalAlignment.Right => 1,
            _ => 0
        };
    }

    private enum Axis
    {
        None,
        X,
        Y
    }

    public void Begin(Point point, long timestampMs)
    {
        _start = point;
        _startMs = timestampMs;
        _axis = Axis.None;
    }

    /// <returns>How far the toast should follow the pointer.</returns>
    public Vector Move(Point point)
    {
        var delta = point - _start;
        if (_axis == Axis.None)
        {
            if (Math.Abs(delta.X) < AxisLockDistance && Math.Abs(delta.Y) < AxisLockDistance)
                return default;
            _axis = Math.Abs(delta.X) > Math.Abs(delta.Y) ? Axis.X : Axis.Y;
        }

        var amount = Amount(delta);
        var followed = IsAllowed(amount) ? amount : Dampen(amount);
        return Along(followed);
    }

    public SwipeResult End(Point point, long timestampMs)
    {
        if (_axis == Axis.None) return SwipeResult.None;

        var amount = Amount(point - _start);
        if (!IsAllowed(amount)) return SwipeResult.None;

        var distance = Math.Abs(amount);
        var velocity = distance / Math.Max(1, timestampMs - _startMs);
        var dismiss = distance >= DismissDistance || (velocity > DismissVelocity && distance >= MinFlickDistance);
        return dismiss ? new SwipeResult(true, Along(Math.Sign(amount))) : SwipeResult.None;
    }

    private double Amount(Vector delta) => _axis == Axis.X ? delta.X : delta.Y;

    private Vector Along(double value) => _axis == Axis.X ? new Vector(value, 0) : new Vector(0, value);

    private bool IsAllowed(double amount)
    {
        var allowed = _axis == Axis.X ? _allowedX : _allowedY;
        return allowed != 0 && Math.Sign(amount) == allowed;
    }

    private static double Dampen(double amount) => amount / (1.5 + Math.Abs(amount) / 20);
}
