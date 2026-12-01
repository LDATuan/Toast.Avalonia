using Avalonia.Layout;

namespace ToastAvalonia.Internal;

internal static class ToastPositionExtensions
{
    public static bool IsTop(this ToastPosition position)
        => position is ToastPosition.TopLeft or ToastPosition.TopCenter or ToastPosition.TopRight;

    /// <summary>The direction the stack grows in on the Y axis: up (-1) at the bottom edge, down (+1) at the top.</summary>
    public static int Lift(this ToastPosition position) => position.IsTop() ? 1 : -1;

    public static HorizontalAlignment Horizontal(this ToastPosition position) => position switch
    {
        ToastPosition.TopLeft or ToastPosition.BottomLeft => HorizontalAlignment.Left,
        ToastPosition.TopCenter or ToastPosition.BottomCenter => HorizontalAlignment.Center,
        _ => HorizontalAlignment.Right
    };
}
