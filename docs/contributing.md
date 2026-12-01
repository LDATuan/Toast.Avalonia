# Contributing

## Build and test

```bash
dotnet build Toast.Avalonia.sln
dotnet test Toast.Avalonia.Tests
```

The tests cover the service, the stacking math and the swipe logic, plus headless UI tests that drive a real
`Toaster` with simulated mouse input.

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
