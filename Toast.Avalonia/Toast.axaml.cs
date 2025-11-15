using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using ToastAvalonia.ViewModels;
using ToastAvalonia.Views;

namespace ToastAvalonia;

public partial class Toast : UserControl
{
    private static Toast? _instance;
    private bool _isHovered;
    internal ObservableCollection<ToastComponentViewModelBase> ToastCollection { get; }
    private readonly List<ToastComponent> _toastComponents  = [];

    public Toast()
    {
        ToastCollection = [];
        InitializeComponent();
    }

    public static void Show(string title, string description, CallBackCommandOption? callBackCommandOption=null, string? callbackButtonName=null)
    {
        var toast = new SimpleToastViewModel(title, description, MessageType.None, callbackButtonName, callBackCommandOption);
        ShowCore(toast);
    }
    public static void Success(string title, string description)
    {
        var toast = new SimpleToastViewModel(title, description, MessageType.Success);
        ShowCore(toast);
    }
    
    public static void Info(string title, string description)
    {
        var toast = new SimpleToastViewModel(title, description, MessageType.Info);
        ShowCore(toast);
    }
    
    public static void Warning(string title, string description)
    {
        var toast = new SimpleToastViewModel(title, description, MessageType.Warning);
        ShowCore(toast);
    }
    
    public static void Error(string title, string description)
    {
        var toast = new SimpleToastViewModel(title, description, MessageType.Error);
        ShowCore(toast);
    }

    public static void Show(ToastComponentViewModelBase viewModel)
    {
        ShowCore(viewModel);
    }

    private static void ShowCore(ToastComponentViewModelBase toast)
    {
        if (_instance == null) throw new InvalidOperationException("ToastContainer is not attached to the visual tree.");
        _instance.ToastCollection.Insert(0, toast);

        _instance.AutoDismissWithHoverSupport(toast).ConfigureAwait(false);
    }

    private void OnPointerEntered(object? sender, PointerEventArgs e)
    {
        _isHovered = true;
        UpdateOnHover(true);
    }

    private void OnPointerExited(object? sender, PointerEventArgs e)
    {
        _isHovered = false;
        UpdateOnHover(false);
    }
    
    private void UpdateOnHover(bool isHovered)
    {
        var height = _toastComponents[0].Bounds.Height;
        if (isHovered)
        {
            var offset = height;
            for (var i = 1; i < _toastComponents.Count; i++)
            {
                _toastComponents[i].UpdateTransform(i, offset, isHovered);
                offset += _toastComponents[i].Bounds.Height;
            }
        }
        else
        {
            for (var i = 1; i < _toastComponents.Count; i++)
            {
                var offset = Math.Floor(-_toastComponents[i].Bounds.Height + height) + i * 12;

                _toastComponents[i].UpdateTransform(i, offset, isHovered);
            }
        }
    }
    
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        base.OnAttachedToVisualTree(e);
        _instance = this;
        var toastComponentDataTemplate = new ToastComponentDataTemplate(ToastDataTemplate);
        toastComponentDataTemplate.OnLoaded += OnToastDataTemplateLoaded;
        
        ItemsControlContainer.ItemTemplate = toastComponentDataTemplate;
    }

    private void OnToastDataTemplateLoaded(object sender, EventArgs e)
    {
        if (sender is not ToastComponent addedToastComponent) return;
        _toastComponents.Insert(0, addedToastComponent);
        addedToastComponent.GetToastHeightHandler += AddedToastComponentOnGetToastHeightHandler;
    }

    private void AddedToastComponentOnGetToastHeightHandler(object sender, double height)
    {
        for (var i = 1; i < _toastComponents.Count; i++)
        {
            var currentOffset = Math.Floor(-_toastComponents[i].Bounds.Height + height) + i * 12;
            _toastComponents[i].UpdateTransform(i, currentOffset, false);
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        base.OnDetachedFromVisualTree(e);
        if (ItemsControlContainer.ItemTemplate is ToastComponentDataTemplate toastComponentDataTemplate)
        {
            toastComponentDataTemplate.OnLoaded -= OnToastDataTemplateLoaded;
        }
        _instance = null;
    }

    public static readonly StyledProperty<IDataTemplate?> ToastDataTemplateProperty =
        AvaloniaProperty.Register<Toast, IDataTemplate?>(nameof(ToastDataTemplate));

    public IDataTemplate? ToastDataTemplate
    {
        get => GetValue(ToastDataTemplateProperty);
        set => SetValue(ToastDataTemplateProperty, value);
    }
    
    private async Task AutoDismissWithHoverSupport(ToastComponentViewModelBase toast)
    {
        try
        {
            var remainingTime = (int)toast.CloseDuration.TotalMilliseconds;
            const int checkInterval = 100; // Check hover state every 100ms
            var cancellationToken = toast.DismissCancellationTokenSource;
            while (remainingTime > 0 && !cancellationToken.IsCancellationRequested)
            {
                if (_isHovered)
                {
                    // ToastHost is hovered, pause the timer for all toasts
                    await Task.Delay(checkInterval, cancellationToken.Token);
                }
                else
                {
                    // ToastHost is not hovered, countdown
                    var delayTime = Math.Min(checkInterval, remainingTime);
                    await Task.Delay(delayTime, cancellationToken.Token);
                    remainingTime -= delayTime;
                }
            }

            if (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(410, cancellationToken.Token);
                if (!cancellationToken.IsCancellationRequested)
                {
                    Dismiss(toast.Id);
                }
            }
        }
        catch (TaskCanceledException)
        {
            // Expected when toast is manually dismissed
        }
    }

    private void Dismiss(Guid toastId)
    {
        var toast = ToastCollection.FirstOrDefault(t => t.Id == toastId);
        if (toast == null) return;
        var indexOfToast = ToastCollection.IndexOf(toast);
        toast.DismissCancellationTokenSource.Cancel();
        toast.DismissCancellationTokenSource.Dispose();
        toast.OnDismiss?.Invoke();
        ToastCollection.Remove(toast);
        if (_toastComponents.ElementAt(indexOfToast) is { } toastComponent)
        {
            _toastComponents.Remove(toastComponent);
        }
    }
}