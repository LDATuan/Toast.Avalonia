using System.Windows.Input;

namespace ToastAvalonia;

internal class ToastViewModel : BindableBase
{
    private int _displayIndex;

    public int DisplayIndex
    {
        get => _displayIndex;
        set => SetField(ref _displayIndex, value);
    }

    public string Title { get; }
    public string Description { get; }
    public string CallBackButtonName { get; } = "OK";
    public ICommand? CallBackCommand { get; }

    public ToastViewModel(string title, string description, CallBackCommandOption? callBackCommandOption)
    {
        _displayIndex = -1;
        Title = title;
        Description = description;
        if (callBackCommandOption is null) return;
        CallBackButtonName = callBackCommandOption.Label;
        CallBackCommand = new RelayCommand( _ => callBackCommandOption.Action() , _ => true, null);
    }
}