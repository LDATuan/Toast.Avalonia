using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace ToastAvalonia.Internal;

/// <summary>
/// The container for one toast inside a <see cref="Toaster"/>. It owns the toast's animation, timer and swipe gesture;
/// the host decides where it goes (<see cref="ToastStackLayout"/>) and what its content looks like.
/// </summary>
/// <remarks>
/// Layout: the card is measured at its natural height but shown at <see cref="DisplayHeight"/>, so toasts tucked behind
/// the front one can be cut to its height. A transparent strip of <see cref="IToastItemHost.Gap"/> sits on the side the
/// stack grows towards, which keeps the pointer "inside" the stack while it moves between expanded toasts.
/// </remarks>
internal sealed class ToastItem : Control, IDisposable
{
    public static readonly StyledProperty<double> DisplayHeightProperty =
        AvaloniaProperty.Register<ToastItem, double>(nameof(DisplayHeight), double.NaN);

    public static readonly StyledProperty<double> ContentOpacityProperty =
        AvaloniaProperty.Register<ToastItem, double>(nameof(ContentOpacity), 1d);

    internal static readonly TimeSpan AnimationDuration = TimeSpan.FromMilliseconds(400);
    internal static readonly TimeSpan ExitDuration = TimeSpan.FromMilliseconds(300);
    private static readonly TimeSpan SwipeSettleDuration = TimeSpan.FromMilliseconds(200);
    private const double ShadowAllowance = 40;

    private readonly IToastItemHost _host;
    private readonly Panel _swipeLayer = new();
    private readonly PausableTimer _timer;
    private readonly Transitions _stackTransitions;
    private readonly Transitions _swipeTransitions;
    private ContentControl? _customHost;
    private SwipeTracker? _swipe;
    private Vector _swipeOffset;
    private Vector _swipeOutDirection;
    private bool _isSwiping;

    static ToastItem()
    {
        AffectsMeasure<ToastItem>(DisplayHeightProperty);
    }

    public ToastItem(ToastEntry entry, IToastItemHost host)
    {
        Entry = entry ?? throw new ArgumentNullException(nameof(entry));
        _host = host ?? throw new ArgumentNullException(nameof(host));
        ViewModel = new ToastViewModel(entry, reason => _host.RequestDismiss(this, reason));
        _timer = new PausableTimer(() => _host.RequestDismiss(this, ToastDismissReason.AutoClose));

        var easing = new CubicEaseOut();
        _stackTransitions =
        [
            new TransformOperationsTransition { Property = RenderTransformProperty, Duration = AnimationDuration, Easing = easing },
            new DoubleTransition { Property = OpacityProperty, Duration = AnimationDuration, Easing = easing },
            new DoubleTransition { Property = DisplayHeightProperty, Duration = AnimationDuration, Easing = easing },
            new DoubleTransition { Property = ContentOpacityProperty, Duration = AnimationDuration, Easing = easing }
        ];
        _swipeTransitions =
        [
            new TransformOperationsTransition { Property = RenderTransformProperty, Duration = SwipeSettleDuration, Easing = easing }
        ];

        Opacity = 0;
        _swipeLayer.RenderTransform = Translate(default);
        LogicalChildren.Add(_swipeLayer);
        VisualChildren.Add(_swipeLayer);

        Entry.Updated += OnEntryUpdated;
        BuildContent();
    }

    public ToastEntry Entry { get; }

    public ToastViewModel ViewModel { get; }

    /// <summary>The height the card would like, before any clipping.</summary>
    public double NaturalHeight { get; private set; }

    /// <summary>The state the item is animating towards.</summary>
    public ToastVisualState State { get; private set; }

    /// <summary>Position in the stack; 0 is the front. Kept as it was when the item started leaving.</summary>
    public int Index { get; set; }

    public bool IsMounted { get; private set; }

    public bool IsExiting { get; private set; }

    public bool CanUserDismiss => Entry.Options.Dismissible && Entry.Type != ToastType.Loading;

    public double DisplayHeight
    {
        get => GetValue(DisplayHeightProperty);
        set => SetValue(DisplayHeightProperty, value);
    }

    public double ContentOpacity
    {
        get => GetValue(ContentOpacityProperty);
        set => SetValue(ContentOpacityProperty, value);
    }

    public void ResetTimer(TimeSpan duration) => _timer.Reset(duration);

    public void SetPaused(bool paused) => _timer.IsPaused = paused;

    /// <summary>Places the item at its entry position without animating, then turns animations on.</summary>
    public void Mount(ToastVisualState enter)
    {
        if (IsMounted) return;

        RenderTransform = StackTransform(enter);
        Opacity = enter.Opacity;
        DisplayHeight = enter.Height;
        ContentOpacity = enter.ContentOpacity;
        State = enter;
        Transitions = _stackTransitions;
        IsMounted = true;
    }

    /// <summary>Animates towards <paramref name="state"/>. Unchanged values are left alone so running animations continue.</summary>
    public void Apply(ToastVisualState state)
    {
        var last = State;
        if (!ToastVisualState.Near(state.TranslateY, last.TranslateY) || !ToastVisualState.Near(state.Scale, last.Scale))
            RenderTransform = StackTransform(state);
        if (!ToastVisualState.Near(state.Height, last.Height)) DisplayHeight = state.Height;
        if (!ToastVisualState.Near(state.ContentOpacity, last.ContentOpacity)) ContentOpacity = state.ContentOpacity;
        if (!ToastVisualState.Near(state.Opacity, last.Opacity)) Opacity = state.Opacity;

        IsHitTestVisible = !IsExiting && state.Opacity > 0;
        State = state;
    }

    /// <summary>Plays the exit animation, then tells the host the item can be removed.</summary>
    public void BeginExit(ToastVisualState exit)
    {
        if (IsExiting) return;

        IsExiting = true;
        IsHitTestVisible = false;
        _timer.Dispose();

        if (!IsMounted)
        {
            _host.OnItemExited(this);
            return;
        }

        if (_swipeOutDirection != default)
        {
            // Keep travelling the way the user threw it.
            var size = Bounds.Size;
            var travel = new Vector(_swipeOutDirection.X * size.Width, _swipeOutDirection.Y * size.Height);
            _swipeLayer.Transitions = _swipeTransitions;
            _swipeLayer.RenderTransform = Translate(_swipeOffset + travel);
            Apply(new ToastVisualState(State.TranslateY, State.Scale, State.Height, State.ContentOpacity, 0, State.Offset));
        }
        else
        {
            Apply(exit);
        }

        DispatcherTimer.RunOnce(() => _host.OnItemExited(this), ExitDuration);
    }

    public void Dispose()
    {
        Entry.Updated -= OnEntryUpdated;
        ViewModel.Dispose();
        _timer.Dispose();
        if (_customHost is not null) _customHost.Content = null;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _swipeLayer.Measure(new Size(availableSize.Width, double.PositiveInfinity));
        var natural = _swipeLayer.DesiredSize.Height;
        if (!ToastVisualState.Near(natural, NaturalHeight))
        {
            NaturalHeight = natural;
            _host.OnItemMeasured(this);
        }

        var display = double.IsNaN(DisplayHeight) ? natural : DisplayHeight;
        var width = double.IsInfinity(availableSize.Width) ? _swipeLayer.DesiredSize.Width : availableSize.Width;
        return new Size(width, display + _host.Gap);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var gap = _host.Gap;
        var display = Math.Max(0, finalSize.Height - gap);
        var growsUp = !_host.Position.IsTop();

        // The card hangs from the edge away from the screen edge, so clipping eats the part hidden under the front toast.
        var cardTop = growsUp ? gap : display - NaturalHeight;
        _swipeLayer.Arrange(new Rect(0, cardTop, finalSize.Width, NaturalHeight));

        var cardEdge = growsUp ? gap : display;
        RenderTransformOrigin = new RelativePoint(finalSize.Width / 2, cardEdge, RelativeUnit.Absolute);

        Clip = display < NaturalHeight - 0.5
            ? new RectangleGeometry(growsUp
                ? new Rect(-ShadowAllowance, -ShadowAllowance, finalSize.Width + 2 * ShadowAllowance, gap + display + ShadowAllowance)
                : new Rect(-ShadowAllowance, 0, finalSize.Width + 2 * ShadowAllowance, display + gap + ShadowAllowance))
            : null;

        InvalidateVisual();
        return finalSize;
    }

    /// <summary>Paints the whole item, gap strip included, with a transparent brush so it takes pointer input.</summary>
    public override void Render(DrawingContext context)
        => context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.Handled || IsExiting || !CanUserDismiss || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        _swipe = new SwipeTracker(_host.Position);
        _swipe.Begin(e.GetPosition(SwipeReference), NowMs());
        _swipeLayer.Transitions = null;
        e.Pointer.Capture(this);
        SetSwiping(true);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_swipe is null) return;

        _swipeOffset = _swipe.Move(e.GetPosition(SwipeReference));
        _swipeLayer.RenderTransform = Translate(_swipeOffset);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (_swipe is null) return;

        var result = _swipe.End(e.GetPosition(SwipeReference), NowMs());
        _swipe = null;
        e.Pointer.Capture(null);
        FinishSwipe(result);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        if (_swipe is null) return;

        _swipe = null;
        FinishSwipe(SwipeResult.None);
    }

    private Visual? SwipeReference => this.GetVisualParent();

    private static long NowMs() => Stopwatch.GetTimestamp() * 1000 / Stopwatch.Frequency;

    private static ITransform StackTransform(ToastVisualState state)
    {
        var builder = TransformOperations.CreateBuilder(2);
        builder.AppendTranslate(0, state.TranslateY);
        builder.AppendScale(state.Scale, state.Scale);
        return builder.Build();
    }

    private static ITransform Translate(Vector offset)
    {
        var builder = TransformOperations.CreateBuilder(1);
        builder.AppendTranslate(offset.X, offset.Y);
        return builder.Build();
    }

    private void FinishSwipe(SwipeResult result)
    {
        SetSwiping(false);

        if (result.Dismiss)
        {
            _swipeOutDirection = result.Direction;
            _host.RequestDismiss(this, ToastDismissReason.Swipe);
            return;
        }

        _swipeLayer.Transitions = _swipeTransitions;
        _swipeOffset = default;
        _swipeLayer.RenderTransform = Translate(default);
    }

    private void SetSwiping(bool isSwiping)
    {
        if (_isSwiping == isSwiping) return;
        _isSwiping = isSwiping;
        _host.OnSwipeChanged(isSwiping);
    }

    private void OnEntryUpdated(object? sender, EventArgs e)
    {
        if (Entry.IsCustom || _customHost is not null)
            BuildContent();
        _host.OnItemUpdated(this);
    }

    private void BuildContent()
    {
        if (_customHost is not null) _customHost.Content = null;
        _customHost = null;
        _swipeLayer.Children.Clear();

        if (Entry.IsCustom)
        {
            _customHost = new ContentControl
            {
                Content = Entry.Content,
                HorizontalContentAlignment = HorizontalAlignment.Stretch
            };
            _customHost.Classes.Add("toast-custom"); // ToasterStyles keeps the content unclipped

            _swipeLayer.Children.Add(_customHost);
        }
        else
        {
            _swipeLayer.Children.Add(new DefaultToastView { DataContext = ViewModel });
        }
    }
}
