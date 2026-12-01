# Contributing

## Build and test

```bash
dotnet build Toast.Avalonia.sln
dotnet test Toast.Avalonia.Tests
```

The tests cover the service, the stacking math and the swipe logic, plus headless UI tests that drive a real
`Toaster` with simulated mouse input. They run on .NET 8 and .NET 10.

## Avalonia 11 and 12

One codebase builds both package lines. `AvaloniaVersion` in [`Directory.Build.props`](../Directory.Build.props)
picks the Avalonia version for every project, and the package version follows it. It defaults to `11.1.0`; pass
`-p:AvaloniaVersion=12.2.1` to build, test or pack against Avalonia 12:

```bash
dotnet test Toast.Avalonia.Tests -p:AvaloniaVersion=12.2.1
```

| `AvaloniaVersion` | Package | Library targets | Test framework |
|---|---|---|---|
| `11.1.0` (default) | 11.1.0 | netstandard2.0, net8.0, net10.0 | xUnit 2 |
| `12.2.1` | 12.2.1 | net8.0, net10.0 | xUnit v3 (required by `Avalonia.Headless.XUnit` 12) |

Run the tests against both lines before a release.

## Pack

```bash
dotnet pack Toast.Avalonia -c Release -o artifacts
dotnet pack Toast.Avalonia -c Release -o artifacts -p:AvaloniaVersion=12.2.1
```

This produces `Toast.Avalonia.11.1.0.nupkg` and `Toast.Avalonia.12.2.1.nupkg`.

## Run the demo

```bash
dotnet run --project Toast.Avalonia.Demo
```

## Regenerate the screenshots and the video

Everything in [`docs/media`](media) is generated from the demo's real UI, rendered headlessly with Skia, so it can
be refreshed after any visual change:

```bash
dotnet run -c Release --project tools/Toast.Avalonia.DocsCapture -- docs/media
```

Pass `screenshots` or `video` as a second argument to generate only one of them. The video and the GIF need
[ffmpeg](https://ffmpeg.org) on the `PATH`. The tour itself (where the cursor goes, the captions) is scripted in
`tools/Toast.Avalonia.DocsCapture/Program.cs`.
