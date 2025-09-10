using System.Windows.Input;

namespace ToastAvalonia;

public class Toast
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string CallBackButtonName { get; set; } 
    public ICommand CallBackCommand { get; set; } 
}