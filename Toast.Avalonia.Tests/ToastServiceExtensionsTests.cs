using System;
using System.Linq;
using System.Threading.Tasks;
using ToastAvalonia;
using Xunit;

namespace Toast.Avalonia.Tests;

public class ToastServiceExtensionsTests
{
    private readonly RecordingToastService _service = new();

    [Theory]
    [InlineData(ToastType.Default)]
    [InlineData(ToastType.Success)]
    [InlineData(ToastType.Info)]
    [InlineData(ToastType.Warning)]
    [InlineData(ToastType.Error)]
    [InlineData(ToastType.Loading)]
    public void Shortcuts_map_to_their_type(ToastType type)
    {
        Func<string, string?, ToastOptions?, string> shortcut = type switch
        {
            ToastType.Success => (t, d, o) => _service.Success(t, d, o),
            ToastType.Info => (t, d, o) => _service.Info(t, d, o),
            ToastType.Warning => (t, d, o) => _service.Warning(t, d, o),
            ToastType.Error => (t, d, o) => _service.Error(t, d, o),
            ToastType.Loading => (t, d, o) => _service.Loading(t, d, o),
            _ => (t, d, o) => _service.Show(t, d, o)
        };

        shortcut("Title", "Description", null);

        var message = Assert.Single(_service.Shown);
        Assert.Equal(type, message.Type);
        Assert.Equal("Title", message.Title);
        Assert.Equal("Description", message.Description);
    }

    [Fact]
    public async Task Promise_turns_the_loading_toast_into_success()
    {
        var work = new TaskCompletionSource<int>();

        var returned = _service.Promise(work.Task, "Saving…", n => $"Saved {n} rows", ex => ex.Message);
        work.SetResult(3);
        Assert.Equal(3, await returned);
        _service.WaitForShown(2);

        var messages = _service.Shown.ToArray();
        Assert.Equal(ToastType.Loading, messages[0].Type);
        Assert.Equal(ToastType.Success, messages[1].Type);
        Assert.Equal("Saved 3 rows", messages[1].Title);
        Assert.Null(messages[0].Options.Id); // the service hands out the id…
        Assert.Equal("id-1", messages[1].Options.Id); // …and the result reuses it to update the same toast
    }

    [Fact]
    public async Task Promise_turns_the_loading_toast_into_error_and_keeps_the_exception()
    {
        var work = new TaskCompletionSource<int>();

        var returned = _service.Promise(work.Task, "Saving…", _ => "Saved", ex => "Failed: " + ex.Message);
        work.SetException(new InvalidOperationException("disk full"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => returned);
        _service.WaitForShown(2);

        var final = _service.Shown.Last();
        Assert.Equal(ToastType.Error, final.Type);
        Assert.Equal("Failed: disk full", final.Title);
    }

    [Fact]
    public async Task Promise_without_result_uses_the_success_text()
    {
        var returned = _service.Promise(Task.CompletedTask, "Working", "Done", _ => "Failed");
        await returned;
        _service.WaitForShown(2);

        Assert.Equal("Done", _service.Shown.Last().Title);
    }

    [Fact]
    public void Promise_keeps_the_callers_id()
    {
        _service.Promise(new TaskCompletionSource<int>().Task, "Working", _ => "Done", _ => "Failed",
            new ToastOptions { Id = "upload" });

        Assert.Equal("upload", _service.Shown.Single().Options.Id);
    }
}
