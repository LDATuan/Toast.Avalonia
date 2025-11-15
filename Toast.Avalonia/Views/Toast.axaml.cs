using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using ToastAvalonia.ViewModels;

namespace ToastAvalonia.Views;

public partial class Toast : UserControl
{
    private static Toast? _instance;
    internal ObservableCollection<IToastViewModel> ToastCollection { get; }
    private readonly List<ToastComponent> _toastComponents  = [];

    public Toast()
    {
        ToastCollection = [];
        InitializeComponent();
    }

    public static void Show(string title, string description, CallBackCommandOption? callBackCommandOption = null)
    {
        if (_instance == null) throw new InvalidOperationException("ToastContainer is not attached to the visual tree.");
        var toast = new SimpleToastViewModel(title, description, callBackCommandOption);
        _instance.ToastCollection.Insert(0, toast);
    }

    public static void Show(IToastViewModel viewModel)
    {
        if (_instance == null) throw new InvalidOperationException("ToastContainer is not attached to the visual tree.");
        _instance.ToastCollection.Insert(0, viewModel);
    }

    private void OnPointerEntered(object? sender, PointerEventArgs e)
    {
        UpdateOnHover(true);
    }

    private void OnPointerExited(object? sender, PointerEventArgs e)
    {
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
}