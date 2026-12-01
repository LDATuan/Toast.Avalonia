using System;
using System.ComponentModel;
using System.Windows.Input;

namespace ToastAvalonia.Internal;

/// <summary>Presentation state of the standard toast layout. Knows nothing about Avalonia controls.</summary>
internal sealed class ToastViewModel : INotifyPropertyChanged, IDisposable
{
    private readonly ToastEntry _entry;
    private readonly Action<ToastDismissReason> _dismiss;
    private bool _useRichColors;
    private bool _showCloseButton;

    public ToastViewModel(ToastEntry entry, Action<ToastDismissReason> dismiss)
    {
        _entry = entry ?? throw new ArgumentNullException(nameof(entry));
        _dismiss = dismiss ?? throw new ArgumentNullException(nameof(dismiss));
        _entry.Updated += OnEntryUpdated;

        ActionCommand = new RelayCommand(ExecuteAction);
        CancelCommand = new RelayCommand(ExecuteCancel);
        CloseCommand = new RelayCommand(() => _dismiss(ToastDismissReason.CloseButton));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string? Title => _entry.Title;
    public bool HasTitle => !string.IsNullOrEmpty(_entry.Title);
    public string? Description => _entry.Description;
    public bool HasDescription => !string.IsNullOrEmpty(_entry.Description);

    public object? Icon => _entry.Options.Icon;
    public bool HasCustomIcon => Icon is not null;
    public bool HasIcon => HasCustomIcon || _entry.Type != ToastType.Default;

    public bool IsSuccess => _entry.Type == ToastType.Success;
    public bool IsInfo => _entry.Type == ToastType.Info;
    public bool IsWarning => _entry.Type == ToastType.Warning;
    public bool IsError => _entry.Type == ToastType.Error;
    public bool IsLoading => _entry.Type == ToastType.Loading;

    public bool ShowSuccessIcon => !HasCustomIcon && IsSuccess;
    public bool ShowInfoIcon => !HasCustomIcon && IsInfo;
    public bool ShowWarningIcon => !HasCustomIcon && IsWarning;
    public bool ShowErrorIcon => !HasCustomIcon && IsError;
    public bool ShowLoadingIcon => !HasCustomIcon && IsLoading;

    public string? ActionLabel => _entry.Options.Action?.Label;
    public bool HasAction => _entry.Options.Action is not null;
    public string? CancelLabel => _entry.Options.Cancel?.Label;
    public bool HasCancel => _entry.Options.Cancel is not null;

    public ICommand ActionCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand CloseCommand { get; }

    public bool UseRichColors
    {
        get => _useRichColors;
        set => SetField(ref _useRichColors, value, nameof(UseRichColors));
    }

    public bool ShowCloseButton
    {
        get => _showCloseButton;
        set => SetField(ref _showCloseButton, value, nameof(ShowCloseButton));
    }

    public void Dispose() => _entry.Updated -= OnEntryUpdated;

    private void ExecuteAction()
    {
        var action = _entry.Options.Action;
        if (action is null) return;

        action.OnClick?.Invoke();
        if (action.DismissOnClick)
            _dismiss(ToastDismissReason.Action);
    }

    private void ExecuteCancel()
    {
        _entry.Options.Cancel?.OnClick?.Invoke();
        _dismiss(ToastDismissReason.Cancel);
    }

    // An empty property name tells bindings that every property may have changed.
    private void OnEntryUpdated(object? sender, EventArgs e)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));

    private void SetField(ref bool field, bool value, string propertyName)
    {
        if (field == value) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
