using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ToastAvalonia;

namespace Toast.Avalonia.Demo.ViewModels;

public partial class MainWindowViewModel(IToastService toasts) : ViewModelBase
{
    private static readonly Random Random = new();
    private int _promiseRuns;

    public ToastPosition[] Positions { get; } = Enum.GetValues<ToastPosition>();

    [ObservableProperty] private ToastPosition _position = ToastPosition.BottomRight;
    [ObservableProperty] private bool _expand;
    [ObservableProperty] private bool _richColors;
    [ObservableProperty] private bool _closeButton;

    private static string When => $"Sunday, December {Random.Next(1, 31)} at 9:00 AM";

    [RelayCommand]
    private void ShowDefault() => toasts.Show("Event has been created");

    [RelayCommand]
    private void ShowDescription() => toasts.Show("Event has been created", When);

    [RelayCommand]
    private void ShowSuccess() => toasts.Success("Event has been created", When);

    [RelayCommand]
    private void ShowInfo() => toasts.Info("Be at the area 10 minutes before the event time");

    [RelayCommand]
    private void ShowWarning() => toasts.Warning("Event start time cannot be earlier than 8am");

    [RelayCommand]
    private void ShowError() => toasts.Error("Event has not been created", "Please try again later.");

    [RelayCommand]
    private void ShowAction() => toasts.Show("Event has been deleted", When, new ToastOptions
    {
        Action = new ToastAction("Undo", () => toasts.Success("Event restored")),
        Cancel = new ToastAction("Close")
    });

    [RelayCommand]
    private Task ShowPromise()
    {
        var fail = _promiseRuns++ % 2 == 1; // alternate, so both outcomes are easy to try
        var work = SaveAsync(fail);
        return toasts.Promise(work, "Saving event…", rows => $"Saved {rows} attendees", ex => $"Could not save: {ex.Message}")
            .ContinueWith(_ => { }, TaskScheduler.Default); // the toast reports failures; the command should not crash
    }

    [RelayCommand]
    private void ShowCustom() => toasts.Custom(
        id => new CustomToastViewModel(id, toasts, "Deployment complete", $"Production · {DateTime.Now:HH:mm:ss}", "🚀"),
        new ToastOptions { Duration = TimeSpan.FromSeconds(8) });

    [RelayCommand]
    private void DismissAll() => toasts.Dismiss();

    private static async Task<int> SaveAsync(bool fail)
    {
        await Task.Delay(TimeSpan.FromSeconds(2));
        if (fail) throw new InvalidOperationException("the server is busy");
        return Random.Next(5, 50);
    }
}
