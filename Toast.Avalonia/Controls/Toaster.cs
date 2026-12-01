using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using ToastAvalonia.Internal;
using ToastAvalonia.Themes;

namespace ToastAvalonia;

/// <summary>
/// Renders toasts from an <see cref="IToastStore"/>: a Sonner-style stack that expands on hover, pauses its timers
/// while the pointer is over it, and lets toasts be swiped away.
/// Put one at the top of your window's root <see cref="Grid"/> (or any panel that gives it the whole window).
/// </summary>
public class Toaster : Control, IToastItemHost
{
    /// <summary>Defines <see cref="Store"/>.</summary>
    public static readonly StyledProperty<IToastStore?> StoreProperty =
        AvaloniaProperty.Register<Toaster, IToastStore?>(nameof(Store));

    /// <summary>Defines <see cref="Position"/>.</summary>
    public static readonly StyledProperty<ToastPosition> PositionProperty =
        AvaloniaProperty.Register<Toaster, ToastPosition>(nameof(Position), ToastPosition.BottomRight);

    /// <summary>Defines <see cref="Expand"/>.</summary>
    public static readonly StyledProperty<bool> ExpandProperty =
        AvaloniaProperty.Register<Toaster, bool>(nameof(Expand));

    /// <summary>Defines <see cref="VisibleToasts"/>.</summary>
    public static readonly StyledProperty<int> VisibleToastsProperty =
        AvaloniaProperty.Register<Toaster, int>(nameof(VisibleToasts), 3, validate: value => value > 0);

    /// <summary>Defines <see cref="Gap"/>.</summary>
    public static readonly StyledProperty<double> GapProperty =
        AvaloniaProperty.Register<Toaster, double>(nameof(Gap), 14d, validate: value => value >= 0);

    /// <summary>Defines <see cref="Offset"/>.</summary>
    public static readonly StyledProperty<Thickness> OffsetProperty =
        AvaloniaProperty.Register<Toaster, Thickness>(nameof(Offset), new Thickness(24));

    /// <summary>Defines <see cref="ToastWidth"/>.</summary>
    public static readonly StyledProperty<double> ToastWidthProperty =
        AvaloniaProperty.Register<Toaster, double>(nameof(ToastWidth), 356d, validate: value => value > 0);

    /// <summary>Defines <see cref="Duration"/>.</summary>
    public static readonly StyledProperty<TimeSpan> DurationProperty =
        AvaloniaProperty.Register<Toaster, TimeSpan>(nameof(Duration), TimeSpan.FromSeconds(4));

    /// <summary>Defines <see cref="RichColors"/>.</summary>
    public static readonly StyledProperty<bool> RichColorsProperty =
        AvaloniaProperty.Register<Toaster, bool>(nameof(RichColors));

    /// <summary>Defines <see cref="CloseButton"/>.</summary>
    public static readonly StyledProperty<bool> CloseButtonProperty =
        AvaloniaProperty.Register<Toaster, bool>(nameof(CloseButton));

    /// <summary>Defines <see cref="ToasterId"/>.</summary>
    public static readonly StyledProperty<string?> ToasterIdProperty =
        AvaloniaProperty.Register<Toaster, string?>(nameof(ToasterId));

    /// <summary>Defines <see cref="Hotkey"/>.</summary>
    public static readonly StyledProperty<KeyGesture?> HotkeyProperty =
        AvaloniaProperty.Register<Toaster, KeyGesture?>(nameof(Hotkey), new KeyGesture(Key.T, KeyModifiers.Alt));

    private readonly List<ToastItem> _items = []; // front (newest) first, leaving items included
    private IToastStore? _store;
    private TopLevel? _topLevel;
    private bool _expandedByKeyboard;
    private int _activeSwipes;

    static Toaster()
    {
        AffectsMeasure<Toaster>(PositionProperty, GapProperty, OffsetProperty, ToastWidthProperty);
        AffectsArrange<Toaster>(ExpandProperty, VisibleToastsProperty, RichColorsProperty, CloseButtonProperty);
    }

    /// <summary>Creates a toaster with the default look.</summary>
    public Toaster()
    {
        Styles.Add(new ToasterStyles());
    }

    /// <summary>Where toasts come from. Defaults to <see cref="ToastService.Shared"/>.</summary>
    public IToastStore? Store
    {
        get => GetValue(StoreProperty);
        set => SetValue(StoreProperty, value);
    }

    /// <summary>The corner or edge toasts stack at. Defaults to <see cref="ToastPosition.BottomRight"/>.</summary>
    public ToastPosition Position
    {
        get => GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }

    /// <summary>Keeps the stack expanded instead of collapsing it until hovered.</summary>
    public bool Expand
    {
        get => GetValue(ExpandProperty);
        set => SetValue(ExpandProperty, value);
    }

    /// <summary>How many toasts can be seen at once. Defaults to 3.</summary>
    public int VisibleToasts
    {
        get => GetValue(VisibleToastsProperty);
        set => SetValue(VisibleToastsProperty, value);
    }

    /// <summary>Space between expanded toasts, and how far each collapsed toast peeks out. Defaults to 14.</summary>
    public double Gap
    {
        get => GetValue(GapProperty);
        set => SetValue(GapProperty, value);
    }

    /// <summary>Distance from the window edges. Defaults to 24.</summary>
    public Thickness Offset
    {
        get => GetValue(OffsetProperty);
        set => SetValue(OffsetProperty, value);
    }

    /// <summary>Toast width; narrower windows shrink it. Defaults to 356.</summary>
    public double ToastWidth
    {
        get => GetValue(ToastWidthProperty);
        set => SetValue(ToastWidthProperty, value);
    }

    /// <summary>Default time before a toast closes on its own. Defaults to 4 seconds.</summary>
    public TimeSpan Duration
    {
        get => GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    /// <summary>Colors success, info, warning and error toasts. Defaults to <c>false</c>.</summary>
    public bool RichColors
    {
        get => GetValue(RichColorsProperty);
        set => SetValue(RichColorsProperty, value);
    }

    /// <summary>Shows a close button on every dismissible toast. Defaults to <c>false</c>.</summary>
    public bool CloseButton
    {
        get => GetValue(CloseButtonProperty);
        set => SetValue(CloseButtonProperty, value);
    }

    /// <summary>When set, only toasts whose <see cref="ToastOptions.ToasterId"/> matches are shown here.</summary>
    public string? ToasterId
    {
        get => GetValue(ToasterIdProperty);
        set => SetValue(ToasterIdProperty, value);
    }

    /// <summary>Toggles the expanded stack from the keyboard. Defaults to Alt+T; Escape collapses it again.</summary>
    public KeyGesture? Hotkey
    {
        get => GetValue(HotkeyProperty);
        set => SetValue(HotkeyProperty, value);
    }

    private bool IsExpanded => Expand || IsPointerOver || _expandedByKeyboard;

    private bool IsPaused => IsPointerOver || _expandedByKeyboard || _activeSwipes > 0;

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Subscribe();

        _topLevel = TopLevel.GetTopLevel(this);
        _topLevel?.AddHandler(KeyDownEvent, OnTopLevelKeyDown, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        Unsubscribe();

        _topLevel?.RemoveHandler(KeyDownEvent, OnTopLevelKeyDown);
        _topLevel = null;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == StoreProperty || change.Property == ToasterIdProperty)
        {
            if (_store is null) return; // not attached yet
            Unsubscribe();
            Subscribe();
        }
        else if (change.Property == IsPointerOverProperty)
        {
            OnInteractionChanged();
        }
        else if (change.Property == GapProperty || change.Property == PositionProperty)
        {
            foreach (var item in _items) item.InvalidateMeasure();
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var width = ToastWidthFor(availableSize.Width);
        foreach (var item in _items)
            item.Measure(new Size(width, double.PositiveInfinity));

        // Toasts float over the window; the toaster itself takes no space.
        return default;
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var width = ToastWidthFor(finalSize.Width);
        var offset = Offset;
        var x = Position.Horizontal() switch
        {
            HorizontalAlignment.Left => offset.Left,
            HorizontalAlignment.Center => (finalSize.Width - width) / 2,
            _ => finalSize.Width - offset.Right - width
        };
        var atTop = Position.IsTop();

        foreach (var item in _items)
        {
            var height = item.DesiredSize.Height;
            var y = atTop ? offset.Top : finalSize.Height - offset.Bottom - height;
            item.Arrange(new Rect(x, y, width, height));
        }

        UpdateStack();
        return finalSize;
    }

    double IToastItemHost.Gap => Gap;

    ToastPosition IToastItemHost.Position => Position;

    void IToastItemHost.RequestDismiss(ToastItem item, ToastDismissReason reason)
        => _store?.Dismiss(item.Entry.Id, reason);

    void IToastItemHost.OnItemMeasured(ToastItem item) => InvalidateArrange();

    void IToastItemHost.OnItemUpdated(ToastItem item)
    {
        item.ResetTimer(DurationFor(item.Entry));
        item.InvalidateMeasure();
        InvalidateArrange();
    }

    void IToastItemHost.OnItemExited(ToastItem item) => RemoveItem(item);

    void IToastItemHost.OnSwipeChanged(bool isSwiping)
    {
        _activeSwipes = Math.Max(0, _activeSwipes + (isSwiping ? 1 : -1));
        OnInteractionChanged();
    }

    private void Subscribe()
    {
        _store = Store ?? ToastService.Shared;
        _store.Added += OnToastAdded;
        _store.Dismissed += OnToastDismissed;

        foreach (var entry in _store.Toasts)
            OnToastAdded(_store, entry);
    }

    private void Unsubscribe()
    {
        if (_store is not null)
        {
            _store.Added -= OnToastAdded;
            _store.Dismissed -= OnToastDismissed;
            _store = null;
        }

        foreach (var item in _items.ToArray())
            RemoveItem(item);
        _expandedByKeyboard = false;
        _activeSwipes = 0;
    }

    private void OnToastAdded(object? sender, ToastEntry entry)
    {
        if (!string.Equals(entry.Options.ToasterId, ToasterId, StringComparison.Ordinal)) return;

        var item = new ToastItem(entry, this);
        _items.Insert(0, item);
        LogicalChildren.Add(item);
        VisualChildren.Add(item);

        item.ResetTimer(DurationFor(entry));
        item.SetPaused(IsPaused);
        InvalidateMeasure();
    }

    private void OnToastDismissed(object? sender, ToastDismissedEventArgs e)
    {
        var item = _items.Find(i => i.Entry == e.Entry && !i.IsExiting);
        if (item is null) return;

        item.BeginExit(ToastStackLayout.Exit(item.State, item.Index, item.NaturalHeight, IsExpanded, Position.Lift()));
        InvalidateArrange();
    }

    private void RemoveItem(ToastItem item)
    {
        if (!_items.Remove(item)) return;

        LogicalChildren.Remove(item);
        VisualChildren.Remove(item);
        item.Dispose();
        InvalidateMeasure();
    }

    private void UpdateStack()
    {
        var active = _items.Where(i => !i.IsExiting).ToList();
        var lift = Position.Lift();
        var states = ToastStackLayout.Arrange(active.Select(i => i.NaturalHeight).ToArray(), IsExpanded, lift, Gap, VisibleToasts);

        for (var i = 0; i < active.Count; i++)
        {
            var item = active[i];
            item.Index = i;
            item.ZIndex = active.Count - i;
            item.ViewModel.UseRichColors = item.Entry.Options.RichColors ?? RichColors;
            item.ViewModel.ShowCloseButton = (item.Entry.Options.CloseButton ?? CloseButton) && item.CanUserDismiss;

            item.Mount(ToastStackLayout.Enter(item.NaturalHeight, lift));
            item.Apply(states[i]);
        }
    }

    private void OnInteractionChanged()
    {
        var paused = IsPaused;
        foreach (var item in _items)
            item.SetPaused(paused);
        InvalidateArrange();
    }

    private void OnTopLevelKeyDown(object? sender, KeyEventArgs e)
    {
        if (_items.Count > 0 && Hotkey?.Matches(e) == true)
        {
            _expandedByKeyboard = !_expandedByKeyboard;
            e.Handled = true;
            OnInteractionChanged();
        }
        else if (_expandedByKeyboard && e.Key == Key.Escape)
        {
            _expandedByKeyboard = false;
            e.Handled = true;
            OnInteractionChanged();
        }
    }

    private TimeSpan DurationFor(ToastEntry entry)
        => entry.Type == ToastType.Loading ? System.Threading.Timeout.InfiniteTimeSpan : entry.Options.Duration ?? Duration;

    private double ToastWidthFor(double available)
    {
        if (double.IsInfinity(available)) return ToastWidth;
        var offset = Offset;
        return Math.Max(0, Math.Min(ToastWidth, available - offset.Left - offset.Right));
    }
}
