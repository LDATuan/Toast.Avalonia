using System.Windows.Input;

namespace ToastAvalonia.ViewModels;

internal class SimpleToastViewModel : ViewModelBase, IToastViewModel
{
    public string Title { get; }
    public string Description { get; }
    public string CallBackButtonName { get; } = "OK";
    public ICommand? CallBackCommand { get; }

    public SimpleToastViewModel(string title, string description, CallBackCommandOption? callBackCommandOption)
    {
        Title = title;
        Description = description;
        if (callBackCommandOption is null) return;
        CallBackButtonName = callBackCommandOption.Label;
        CallBackCommand = new RelayCommand( _ => callBackCommandOption.Action() , _ => true, null);
    }
}