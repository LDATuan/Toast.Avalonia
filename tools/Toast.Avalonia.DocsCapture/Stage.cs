using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Toast.Avalonia.DocsCapture;

/// <summary>
/// A headless window that frames the demo UI like a desktop app window, with a scripted cursor and captions.
/// Coordinates passed in are stage coordinates (logical pixels of the framed scene).
/// </summary>
internal sealed class Stage
{
    public const double ContentWidth = 900;
    public const double ContentHeight = 600;
    private const double TitleBarHeight = 32;
    private const double Side = 48;
    private const double Top = 64;
    private const double Bottom = 48;

    private readonly Window _window;
    private readonly Grid _scene;
    private readonly Border _background;
    private readonly Border _card;
    private readonly Border _titleBar;
    private readonly TextBlock _title;
    private readonly Canvas _cursorLayer;
    private readonly Control _cursor;
    private readonly ScaleTransform _cursorPress = new(1, 1);
    private readonly Border _caption;
    private readonly TextBlock _captionText;
    private Point _cursorPosition = new(SceneWidth * 0.62, SceneHeight * 0.9);

    public Stage(Control content, double scale)
    {
        Scale = scale;

        _title = new TextBlock { Text = "Toast.Avalonia Demo", FontSize = 12, FontWeight = FontWeight.Medium, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        var dots = new StackPanel
        {
            Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(14, 0), VerticalAlignment = VerticalAlignment.Center,
            Children = { Dot("#FF5F57"), Dot("#FEBC2E"), Dot("#28C840") }
        };
        _titleBar = new Border { Height = TitleBarHeight, BorderThickness = new Thickness(0, 0, 0, 1), Child = new Panel { Children = { dots, _title } } };
        DockPanel.SetDock(_titleBar, Dock.Top);

        var host = new Panel { Width = ContentWidth, Height = ContentHeight, Children = { content } };
        _card = new Border
        {
            CornerRadius = new CornerRadius(12), ClipToBounds = true, BorderThickness = new Thickness(1),
            BoxShadow = BoxShadows.Parse("0 24 60 0 #40000000"),
            Margin = new Thickness(Side, Top, Side, Bottom),
            Child = new DockPanel { Children = { _titleBar, host } }
        };

        _captionText = new TextBlock { Foreground = Brushes.White, FontSize = 13, FontWeight = FontWeight.SemiBold };
        _caption = new Border
        {
            Background = new SolidColorBrush(Color.Parse("#18181B")), CornerRadius = new CornerRadius(999), Padding = new Thickness(16, 7),
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 16, 0, 0),
            Opacity = 0, Child = _captionText,
            Transitions = [new DoubleTransition { Property = Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(250) }]
        };

        _cursor = new Path
        {
            Data = Geometry.Parse("M0,0 L0,17.5 L4.6,13.2 L7.6,20.2 L10.6,18.9 L7.7,12.1 L13.6,12.1 Z"),
            Fill = Brushes.Black, Stroke = Brushes.White, StrokeThickness = 1.4, StrokeJoin = PenLineJoin.Round,
            RenderTransform = _cursorPress, RenderTransformOrigin = new RelativePoint(0, 0, RelativeUnit.Relative), IsVisible = false
        };
        _cursorLayer = new Canvas { IsHitTestVisible = false, Children = { _cursor } };

        _background = new Border();
        _scene = new Grid { Width = SceneWidth, Height = SceneHeight, Children = { _background, _card, _caption, _cursorLayer } };

        _window = new Window
        {
            Width = SceneWidth * scale, Height = SceneHeight * scale,
            Content = new LayoutTransformControl { LayoutTransform = new ScaleTransform(scale, scale), Child = _scene }
        };
        ApplyTheme(ThemeVariant.Light);
        _window.Show();
        Pump();
        PlaceCursor(_cursorPosition);
    }

    public static double SceneWidth => ContentWidth + 2 * Side;
    public static double SceneHeight => ContentHeight + TitleBarHeight + Top + Bottom;

    public double Scale { get; }
    public TopLevel TopLevel => _window;
    public int PixelWidth => (int)(SceneWidth * Scale);
    public int PixelHeight => (int)(SceneHeight * Scale);

    /// <summary>Called after every pumped frame; the video recorder hooks in here.</summary>
    public Action<TopLevel>? OnFrame { get; set; }

    public void ApplyTheme(ThemeVariant theme)
    {
        Application.Current!.RequestedThemeVariant = theme;
        var dark = theme == ThemeVariant.Dark;
        _background.Background = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops = dark
                ? [new GradientStop(Color.Parse("#27272A"), 0), new GradientStop(Color.Parse("#09090B"), 1)]
                : [new GradientStop(Color.Parse("#EEF2FF"), 0), new GradientStop(Color.Parse("#E4E4E7"), 1)]
        };
        _card.Background = new SolidColorBrush(Color.Parse(dark ? "#1C1C1C" : "#FFFFFF"));
        _card.BorderBrush = new SolidColorBrush(Color.Parse(dark ? "#3F3F46" : "#D4D4D8"));
        _titleBar.Background = new SolidColorBrush(Color.Parse(dark ? "#232323" : "#F4F4F5"));
        _titleBar.BorderBrush = new SolidColorBrush(Color.Parse(dark ? "#2E2E2E" : "#E4E4E7"));
        _title.Foreground = new SolidColorBrush(Color.Parse(dark ? "#A1A1AA" : "#52525B"));
    }

    public bool CursorVisible
    {
        get => _cursor.IsVisible;
        set => _cursor.IsVisible = value;
    }

    public T Find<T>(Func<T, bool>? match = null) where T : Visual
        => _scene.GetVisualDescendants().OfType<T>().First(v => match?.Invoke(v) ?? true);

    public Button Button(string text)
        => Find<Button>(b => b.IsEffectivelyVisible && Equals(b.Content, text));

    /// <summary>The centre of <paramref name="visual"/>, plus an optional offset, in stage coordinates.</summary>
    public Point Center(Visual visual, double dx = 0, double dy = 0)
        => visual.TranslatePoint(new Point(visual.Bounds.Width / 2 + dx, visual.Bounds.Height / 2 + dy), _scene)
           ?? throw new InvalidOperationException("Visual is not on stage.");

    public void Caption(string? text)
    {
        if (text is null)
        {
            _caption.Opacity = 0;
            return;
        }

        _captionText.Text = text;
        _caption.Opacity = 1;
    }

    /// <summary>Runs the dispatcher (input, timers, animations) and records frames for <paramref name="milliseconds"/>.</summary>
    public void Wait(int milliseconds)
    {
        var clock = Stopwatch.StartNew();
        do Pump();
        while (clock.ElapsedMilliseconds < milliseconds);
    }

    public void MoveTo(Point target, int milliseconds = 600, bool drag = false)
    {
        var start = _cursorPosition;
        var easing = new CubicEaseInOut();
        var clock = Stopwatch.StartNew();
        while (true)
        {
            var t = Math.Min(1, clock.Elapsed.TotalMilliseconds / milliseconds);
            var e = easing.Ease(t);
            var point = new Point(start.X + (target.X - start.X) * e, start.Y + (target.Y - start.Y) * e);
            PlaceCursor(point);
            _window.MouseMove(ToWindow(point), drag ? RawInputModifiers.LeftMouseButton : RawInputModifiers.None);
            Pump();
            if (t >= 1) break;
        }
    }

    public void Click(Point target, int travelMs = 600)
    {
        MoveTo(target, travelMs);
        Press();
        Wait(90);
        Release();
        Wait(150);
    }

    public void Click(Visual visual, int travelMs = 600) => Click(Center(visual), travelMs);

    public void Drag(Point from, Point to, int travelMs = 600, int dragMs = 350)
    {
        MoveTo(from, travelMs);
        Press();
        Wait(80);
        MoveTo(to, dragMs, drag: true);
        Release();
    }

    public void Pump()
    {
        using (var stop = new CancellationTokenSource(8))
            Dispatcher.UIThread.MainLoop(stop.Token);
        OnFrame?.Invoke(_window);
    }

    public void Settle() => Wait(700);

    public void Screenshot(string path)
    {
        Settle();
        // Avalonia 12 marks Save(path) obsolete, but its replacement does not exist in 11 and this tool builds on both.
#pragma warning disable CS0618
        _window.CaptureRenderedFrame()!.Save(path);
#pragma warning restore CS0618
        Console.WriteLine($"  {System.IO.Path.GetFileName(path)}");
    }

    private void Press()
    {
        _cursorPress.ScaleX = _cursorPress.ScaleY = 0.85;
        _window.MouseDown(ToWindow(_cursorPosition), MouseButton.Left);
    }

    private void Release()
    {
        _cursorPress.ScaleX = _cursorPress.ScaleY = 1;
        _window.MouseUp(ToWindow(_cursorPosition), MouseButton.Left);
    }

    private void PlaceCursor(Point point)
    {
        _cursorPosition = point;
        Canvas.SetLeft(_cursor, point.X);
        Canvas.SetTop(_cursor, point.Y);
    }

    private Point ToWindow(Point stagePoint) => _scene.TranslatePoint(stagePoint, _window) ?? stagePoint;

    private static Ellipse Dot(string color)
        => new() { Width = 12, Height = 12, Fill = new SolidColorBrush(Color.Parse(color)) };
}
