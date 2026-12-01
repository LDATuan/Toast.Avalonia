using System;

namespace ToastAvalonia.Internal;

/// <summary>Where one toast should sit and how it should look. The view animates towards it.</summary>
internal readonly struct ToastVisualState : IEquatable<ToastVisualState>
{
    private const double Tolerance = 0.01;

    public ToastVisualState(double translateY, double scale, double height, double contentOpacity, double opacity, double offset = 0)
    {
        TranslateY = translateY;
        Scale = scale;
        Height = height;
        ContentOpacity = contentOpacity;
        Opacity = opacity;
        Offset = offset;
    }

    /// <summary>Vertical shift from the toast's resting place at the edge.</summary>
    public double TranslateY { get; }

    public double Scale { get; }

    /// <summary>The height the toast is shown at; behind toasts are clipped to the front toast's height.</summary>
    public double Height { get; }

    /// <summary>Opacity of the text and buttons, which fade out on toasts tucked behind the front one.</summary>
    public double ContentOpacity { get; }

    public double Opacity { get; }

    /// <summary>Distance from the edge to this toast when the stack is expanded.</summary>
    public double Offset { get; }

    public bool Equals(ToastVisualState other)
        => Near(TranslateY, other.TranslateY) && Near(Scale, other.Scale) && Near(Height, other.Height)
           && Near(ContentOpacity, other.ContentOpacity) && Near(Opacity, other.Opacity) && Near(Offset, other.Offset);

    public override bool Equals(object? obj) => obj is ToastVisualState other && Equals(other);

    public override int GetHashCode() => TranslateY.GetHashCode() ^ Scale.GetHashCode() ^ Height.GetHashCode();

    public override string ToString()
        => $"Y={TranslateY:0.##} S={Scale:0.##} H={Height:0.##} C={ContentOpacity:0.##} O={Opacity:0.##} Off={Offset:0.##}";

    internal static bool Near(double a, double b) => Math.Abs(a - b) < Tolerance;
}
