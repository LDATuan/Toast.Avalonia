using System;

namespace ToastAvalonia;

public class CallBackCommandOption(string label, Action action)
{
    public string Label { get;  } = label;
    public Action Action { get; } = action;
}