using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Platform;

namespace Toast.Avalonia.DocsCapture;

/// <summary>
/// Streams frames to ffmpeg at a constant frame rate that follows the wall clock: captures that come early are
/// skipped and late ones are repeated, so animations play back at their real speed.
/// </summary>
internal sealed class VideoRecorder : IDisposable
{
    private readonly Process _ffmpeg;
    private readonly BlockingCollection<byte[]> _queue = new(boundedCapacity: 240);
    private readonly Thread _writer;
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly double _fps;
    private readonly int _width;
    private readonly int _height;
    private long _framesWritten;

    public VideoRecorder(string path, int width, int height, PixelFormat format, double fps = 60)
    {
        _width = width;
        _height = height;
        _fps = fps;
        var pixelFormat = format == PixelFormat.Bgra8888 ? "bgra" : "rgba";

        _ffmpeg = Process.Start(new ProcessStartInfo("ffmpeg")
        {
            ArgumentList =
            {
                "-y", "-loglevel", "error",
                "-f", "rawvideo", "-pix_fmt", pixelFormat, "-s", $"{width}x{height}", "-r", fps.ToString(System.Globalization.CultureInfo.InvariantCulture),
                "-i", "-",
                "-c:v", "libx264", "-preset", "slow", "-crf", "20", "-pix_fmt", "yuv420p", "-movflags", "+faststart",
                path
            },
            RedirectStandardInput = true,
            UseShellExecute = false
        }) ?? throw new InvalidOperationException("Could not start ffmpeg.");

        _writer = new Thread(() =>
        {
            var stdin = _ffmpeg.StandardInput.BaseStream;
            foreach (var frame in _queue.GetConsumingEnumerable())
                stdin.Write(frame, 0, frame.Length);
            stdin.Close();
        }) { IsBackground = true, Name = "ffmpeg writer" };
        _writer.Start();
    }

    public void Capture(TopLevel topLevel)
    {
        // Frames owed so far on the wall clock. Ahead of schedule: skip this capture. Behind: repeat it.
        var due = (long)(_clock.Elapsed.TotalSeconds * _fps) + 1;
        if (_framesWritten >= due) return;

        var frame = Grab(topLevel);
        while (_framesWritten < due)
        {
            _queue.Add(frame);
            _framesWritten++;
        }
    }

    public void Dispose()
    {
        _queue.CompleteAdding();
        _writer.Join();
        _ffmpeg.WaitForExit();
        if (_ffmpeg.ExitCode != 0) throw new InvalidOperationException($"ffmpeg exited with code {_ffmpeg.ExitCode}.");
    }

    private byte[] Grab(TopLevel topLevel)
    {
        using var bitmap = topLevel.CaptureRenderedFrame() ?? throw new InvalidOperationException("No frame rendered.");
        using var buffer = bitmap.Lock();
        var rowBytes = _width * 4;
        var pixels = new byte[rowBytes * _height];
        for (var y = 0; y < _height; y++)
            Marshal.Copy(buffer.Address + y * buffer.RowBytes, pixels, y * rowBytes, rowBytes);
        return pixels;
    }
}
