using System.IO;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace MikroIDE.Services;

public sealed record ProcessRunResult(int ExitCode, TimeSpan Duration, IReadOnlyList<string> Output)
{
    public bool Success => ExitCode == 0;
}

public sealed class ProcessRunner
{
    public async Task<ProcessRunResult> RunAsync(string executable, IEnumerable<string> arguments, string? workingDirectory = null,
        Action<string, bool>? lineReceived = null, CancellationToken cancellationToken = default)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = executable,
            WorkingDirectory = string.IsNullOrWhiteSpace(workingDirectory) ? Environment.CurrentDirectory : workingDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        foreach (var argument in arguments) startInfo.ArgumentList.Add(argument);
        using var process = new Process { StartInfo = startInfo, EnableRaisingEvents = true };
        var output = new ConcurrentQueue<string>();
        var stopwatch = Stopwatch.StartNew();
        try
        {
            if (!process.Start()) throw new InvalidOperationException($"Could not start process: {executable}");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new InvalidOperationException($"Failed to start '{executable}'. Check its path and permissions. {ex.Message}", ex);
        }

        async Task ReadStreamAsync(StreamReader reader, bool isError)
        {
            while (await reader.ReadLineAsync().ConfigureAwait(false) is { } line)
            {
                output.Enqueue(line);
                try { lineReceived?.Invoke(line, isError); } catch { }
            }
        }

        var stdoutTask = ReadStreamAsync(process.StandardOutput, false);
        var stderrTask = ReadStreamAsync(process.StandardError, true);
        try
        {
            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            try { if (!process.HasExited) process.Kill(entireProcessTree: true); } catch { }
            await Task.WhenAll(stdoutTask, stderrTask).ConfigureAwait(false);
            throw;
        }
        await Task.WhenAll(stdoutTask, stderrTask).ConfigureAwait(false);
        stopwatch.Stop();
        return new ProcessRunResult(process.ExitCode, stopwatch.Elapsed, output.ToArray());
    }
}
