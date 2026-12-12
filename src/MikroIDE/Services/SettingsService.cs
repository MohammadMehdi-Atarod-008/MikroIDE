using System.IO;
using System.Text.Json;
using MikroIDE.Models;

namespace MikroIDE.Services;

public sealed class SettingsService
{
    private readonly string _filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MikroIDE", "settings.json");
    public AppSettingsModel Current { get; private set; } = new();
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public async Task LoadAsync()
    {
        try
        {
            if (File.Exists(_filePath))
                Current = JsonSerializer.Deserialize<AppSettingsModel>(await File.ReadAllTextAsync(_filePath), JsonOptions) ?? new AppSettingsModel();
        }
        catch { Current = new AppSettingsModel(); }
        if (string.IsNullOrWhiteSpace(Current.WorkspacePath)) Current.WorkspacePath = new AppSettingsModel().WorkspacePath;
        if (string.IsNullOrWhiteSpace(Current.ToolchainPath)) Current.ToolchainPath = new AppSettingsModel().ToolchainPath;
        if (string.IsNullOrWhiteSpace(Current.LibraryPath)) Current.LibraryPath = new AppSettingsModel().LibraryPath;
        if (string.IsNullOrWhiteSpace(Current.ArduinoCliPath)) Current.ArduinoCliPath = "arduino-cli.exe";
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        Directory.CreateDirectory(Current.WorkspacePath);
        Directory.CreateDirectory(Current.ToolchainPath);
        Directory.CreateDirectory(Current.LibraryPath);
    }

    public async Task SaveAsync()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        await File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(Current, JsonOptions));
        Directory.CreateDirectory(Current.WorkspacePath);
        Directory.CreateDirectory(Current.ToolchainPath);
        Directory.CreateDirectory(Current.LibraryPath);
    }
}
