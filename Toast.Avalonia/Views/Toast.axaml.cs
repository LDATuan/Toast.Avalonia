using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.LogicalTree;
using ToastAvalonia.ViewModels;

namespace ToastAvalonia.Views;

public partial class Toast : UserControl
{
    private static Toast? _instance;
    internal ObservableCollection<IToastViewModel> ToastCollection { get; }
    private List<ToastComponent> _toastComponents  = [];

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
        foreach (var content in ItemsControlContainer.GetLogicalChildren().OfType<ContentPresenter>())
        {
            if (content.Child is ToastComponent toastComponent)
            {
                toastComponent.OnParentHover(isHovered);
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
        if (sender is not ToastComponent toastComponent) return;
        _toastComponents.Insert(0, toastComponent);

        for (var i = 1; i < _toastComponents.Count; i++)
            _toastComponents[i].DisplayIndex = i;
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