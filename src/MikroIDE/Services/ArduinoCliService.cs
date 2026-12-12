using System.IO;
using MikroIDE.Models;

namespace MikroIDE.Services;

public sealed class ArduinoCliService
{
    private readonly ProcessRunner _runner;
    private readonly SettingsService _settings;
    public ArduinoCliService(ProcessRunner runner, SettingsService settings) { _runner = runner; _settings = settings; }
    public string Executable => string.IsNullOrWhiteSpace(_settings.Current.ArduinoCliPath) ? "arduino-cli.exe" : _settings.Current.ArduinoCliPath;

    public Task<ProcessRunResult> GetVersionAsync(Action<string, bool>? output = null, CancellationToken ct = default) =>
        _runner.RunAsync(Executable, new[] { "version" }, null, output, ct);

    public async Task<ProcessRunResult> CompileAsync(string projectPath, BoardProfile board, Action<string, bool>? output = null, CancellationToken ct = default)
    {
        if (!Directory.Exists(projectPath)) throw new DirectoryNotFoundException(projectPath);
        var buildDirectory = Path.Combine(projectPath, "build");
        Directory.CreateDirectory(buildDirectory);
        var args = new[] { "compile", "--fqbn", board.Fqbn, "--warnings", "all", "--output-dir", buildDirectory, projectPath };
        return await _runner.RunAsync(Executable, args, projectPath, output, ct);
    }

    public async Task<ProcessRunResult> UploadAsync(string projectPath, BoardProfile board, string port, Action<string, bool>? output = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(port)) throw new ArgumentException("A serial port is required.", nameof(port));
        // Arduino CLI's upload command does not compile a sketch. Always compile first,
        // then upload the exact artifacts produced in the project's build directory.
        var compile = await CompileAsync(projectPath, board, output, ct);
        if (!compile.Success) return compile;
        var buildDirectory = Path.Combine(projectPath, "build");
        var args = new[] { "upload", "--fqbn", board.Fqbn, "--port", port, "--verify", "--input-dir", buildDirectory };
        var upload = await _runner.RunAsync(Executable, args, projectPath, output, ct);
        return new ProcessRunResult(upload.ExitCode, compile.Duration + upload.Duration, compile.Output.Concat(upload.Output).ToArray());
    }

    public Task<ProcessRunResult> SearchLibrariesAsync(string query, Action<string, bool>? output = null, CancellationToken ct = default) =>
        _runner.RunAsync(Executable, new[] { "lib", "search", query }, null, output, ct);

    public Task<ProcessRunResult> InstallLibraryAsync(string nameOrVersion, Action<string, bool>? output = null, CancellationToken ct = default) =>
        _runner.RunAsync(Executable, new[] { "lib", "install", nameOrVersion }, null, output, ct);

    public Task<ProcessRunResult> UninstallLibraryAsync(string name, Action<string, bool>? output = null, CancellationToken ct = default) =>
        _runner.RunAsync(Executable, new[] { "lib", "uninstall", name }, null, output, ct);

    public Task<ProcessRunResult> ListLibrariesAsync(Action<string, bool>? output = null, CancellationToken ct = default) =>
        _runner.RunAsync(Executable, new[] { "lib", "list" }, null, output, ct);

    public Task<ProcessRunResult> ListCoresAsync(Action<string, bool>? output = null, CancellationToken ct = default) =>
        _runner.RunAsync(Executable, new[] { "core", "list" }, null, output, ct);

    public Task<ProcessRunResult> InstallCoreAsync(string package, Action<string, bool>? output = null, CancellationToken ct = default) =>
        _runner.RunAsync(Executable, new[] { "core", "install", package }, null, output, ct);

    public Task<ProcessRunResult> UpdateIndexesAsync(Action<string, bool>? output = null, CancellationToken ct = default) =>
        _runner.RunAsync(Executable, new[] { "core", "update-index" }, null, output, ct);
}
