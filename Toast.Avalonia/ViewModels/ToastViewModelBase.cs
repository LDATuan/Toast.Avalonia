namespace ToastAvalonia.ViewModels;

public abstract class ToastViewModelBase : ViewModelBase
{
    private int _displayIndex = -1;

    public int DisplayIndex
    {
        get => _displayIndex;
        set => SetField(ref _displayIndex, value);
    }
}