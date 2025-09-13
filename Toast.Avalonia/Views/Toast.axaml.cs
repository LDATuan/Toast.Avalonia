using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.LogicalTree;
using ToastAvalonia.ViewModels;

namespace ToastAvalonia.Views;

public partial class Toast : UserControl
{
    private static Toast? _instance;
    internal ObservableCollection<ToastViewModel> ToastCollection { get; }
    public Toast()
    {
        InitializeComponent();
        ToastCollection = new ObservableCollection<ToastViewModel>();
        ToastCollection.CollectionChanged += ToastOnCollectionChanged;
    }

    private void ToastOnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        for (var i = 0; i < ToastCollection.Count; i++)
        {
            ToastCollection[i].DisplayIndex = i;
        }
    }

    public static void Show(string title, string description, CallBackCommandOption? callBackCommandOption = null)
    {
        if (_instance == null) throw new InvalidOperationException("ToastContainer is not attached to the visual tree.");
        var toast = new ToastViewModel(title, description, callBackCommandOption);
        _instance.ToastCollection.Insert(0, toast);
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
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        base.OnDetachedFromVisualTree(e);
        _instance = null;
    }
}