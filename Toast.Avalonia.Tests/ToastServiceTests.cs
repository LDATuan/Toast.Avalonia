using System;
using System.Collections.Generic;
using ToastAvalonia;
using Xunit;

namespace Toast.Avalonia.Tests;

public class ToastServiceTests
{
    private readonly ToastService _service = new(new InlineDispatcher());
    private IToastStore Store => _service;

    [Fact]
    public void Show_adds_a_toast_and_returns_its_id()
    {
        ToastEntry? added = null;
        Store.Added += (_, e) => added = e;

        var id = _service.Success("Saved", "All good");

        Assert.NotNull(added);
        Assert.Equal(id, added!.Id);
        Assert.Equal(ToastType.Success, added.Type);
        Assert.Equal("Saved", added.Title);
        Assert.Equal("All good", added.Description);
        Assert.Single(Store.Toasts);
    }

    [Fact]
    public void Ids_are_unique()
    {
        var first = _service.Show("a");
        var second = _service.Show("b");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Showing_an_existing_id_updates_in_place()
    {
        var id = _service.Loading("Uploading");
        var entry = Store.Toasts[0];
        var added = 0;
        var updated = 0;
        Store.Added += (_, _) => added++;
        entry.Updated += (_, _) => updated++;

        var sameId = _service.Success("Uploaded", options: new ToastOptions { Id = id });

        Assert.Equal(id, sameId);
        Assert.Equal(0, added);
        Assert.Equal(1, updated);
        Assert.Single(Store.Toasts);
        Assert.Equal(ToastType.Success, entry.Type);
        Assert.Equal("Uploaded", entry.Title);
    }

    [Fact]
    public void Dismiss_removes_the_toast_and_reports_the_reason()
    {
        var dismissedIds = new List<string>();
        var id = _service.Show("Bye", options: new ToastOptions { OnDismiss = dismissedIds.Add });
        ToastDismissedEventArgs? args = null;
        Store.Dismissed += (_, e) => args = e;

        Store.Dismiss(id, ToastDismissReason.CloseButton);

        Assert.Empty(Store.Toasts);
        Assert.Equal(ToastDismissReason.CloseButton, args!.Reason);
        Assert.Equal([id], dismissedIds);
    }

    [Fact]
    public void Auto_close_calls_OnAutoClose_instead_of_OnDismiss()
    {
        var autoClosed = new List<string>();
        var dismissed = new List<string>();
        var id = _service.Show("Bye", options: new ToastOptions { OnAutoClose = autoClosed.Add, OnDismiss = dismissed.Add });

        Store.Dismiss(id, ToastDismissReason.AutoClose);

        Assert.Equal([id], autoClosed);
        Assert.Empty(dismissed);
    }

    [Fact]
    public void Dismiss_without_id_clears_every_toast()
    {
        _service.Show("a");
        _service.Show("b");
        var dismissed = 0;
        Store.Dismissed += (_, _) => dismissed++;

        _service.Dismiss();

        Assert.Empty(Store.Toasts);
        Assert.Equal(2, dismissed);
    }

    [Fact]
    public void Dismissing_an_unknown_id_is_ignored()
    {
        _service.Show("a");

        _service.Dismiss("nope");

        Assert.Single(Store.Toasts);
    }

    [Fact]
    public void Changes_wait_for_the_dispatcher()
    {
        var dispatcher = new QueuedDispatcher();
        var service = new ToastService(dispatcher);

        var id = service.Show(new ToastMessage(ToastType.Info, "Later"));

        Assert.NotNull(id);
        Assert.Empty(((IToastStore)service).Toasts);

        dispatcher.Flush();

        Assert.Single(((IToastStore)service).Toasts);
    }

    [Fact]
    public void Options_are_copied_so_callers_can_reuse_them()
    {
        var options = new ToastOptions { RichColors = true };
        _service.Show("a", options: options);

        options.RichColors = false;

        Assert.True(Store.Toasts[0].Options.RichColors);
    }

    [Fact]
    public void Custom_content_is_built_with_the_toast_id()
    {
        var id = _service.Custom(toastId => "content for " + toastId);

        var entry = Store.Toasts[0];
        Assert.True(entry.IsCustom);
        Assert.Equal("content for " + id, entry.Content);
    }

    [Fact]
    public void Null_dispatcher_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => new ToastService(null!));
    }
}
