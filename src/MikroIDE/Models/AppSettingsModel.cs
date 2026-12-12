using System.IO;
namespace MikroIDE.Models;

public sealed class AppSettingsModel
{
    public string Language { get; set; } = "fa";
    public string Theme { get; set; } = "Dark";
    public string ArduinoCliPath { get; set; } = "arduino-cli.exe";
    public string EsptoolPath { get; set; } = "esptool.exe";
    public string WorkspacePath { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "MikroIDE");
    public string ToolchainPath { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MikroIDE", "tools");
    public string LibraryPath { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MikroIDE", "libraries");
    public string EditorFont { get; set; } = "Cascadia Code";
    public double EditorFontSize { get; set; } = 14;
    public int SerialBaudRate { get; set; } = 115200;
    public bool AutoSave { get; set; } = true;
}
