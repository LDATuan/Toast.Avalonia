using System;
using System.Windows.Input;
using ToastAvalonia.Utilities;

namespace ToastAvalonia.ViewModels;

internal class RelayCommand : ICommand
{
    private readonly Func<object, bool> _canExecuteFunc;
    private readonly Action<object> _executeFunc;

    public RelayCommand(Action<object> executeFunc, Func<object, bool>? canExecuteFunc, IObservable<bool>? canExecuteChangedObservable)
    {
        _canExecuteFunc = canExecuteFunc ?? (_ => true);
        _executeFunc = executeFunc;
        canExecuteChangedObservable?.Subscribe(_ => OnCanExecuteChanged());
    }

    public bool CanExecute(object parameter)
    {
        return _canExecuteFunc(parameter);
    }

    public void Execute(object parameter)
    {
        _executeFunc(parameter);
    }

    public event EventHandler? CanExecuteChanged;

    protected internal virtual void OnCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}