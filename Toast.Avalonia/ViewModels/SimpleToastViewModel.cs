using System.Windows.Input;

namespace ToastAvalonia.ViewModels;

internal enum MessageType
{
    Info,
    Success,
    Warning,
    Error,
    None
}
internal class SimpleToastViewModel : ToastComponentViewModelBase
{
    public string Title { get; }
    public string Description { get; }
    public string CallBackButtonName { get; }
    public ICommand? CallBackCommand { get; }
    public MessageType MessageType { get; }

    public SimpleToastViewModel(string title, string description, MessageType messageType, string? callBackButtonName=null, CallBackCommandOption? callBackCommandOption=null)
    {
        Title = title;
        Description = description;
        MessageType = messageType;
        CallBackButtonName = callBackButtonName ?? "OK";
        if (callBackCommandOption is null) return;
        CallBackButtonName = callBackCommandOption.Label;
        CallBackCommand = new RelayCommand( _ => callBackCommandOption.Action() , _ => true, null);
    }
}