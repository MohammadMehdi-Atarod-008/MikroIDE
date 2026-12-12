using System.IO;
using MikroIDE.Models;
using MikroIDE.Services;

static void Assert(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException("SMOKE TEST FAILED: " + message);
    Console.WriteLine("[PASS] " + message);
}

Assert(BoardProfile.All.Any(x => x.Id == "nodemcu" && x.Fqbn == "esp8266:esp8266:nodemcuv2"), "NodeMCU ESP8266 board profile exists");
Assert(BoardProfile.All.Any(x => x.Id == "d1mini"), "Wemos D1 mini board profile exists");
Assert(BoardProfile.All.Any(x => x.Id == "esp32"), "ESP32 board profile exists");

var temporaryRoot = Path.Combine(Path.GetTempPath(), "MikroIDE-SmokeTests-" + Guid.NewGuid().ToString("N"));
try
{
    var projectService = new ProjectService();
    var projectPath = projectService.CreateProject(temporaryRoot, "MikroIDE_Smoke", "ESP8266");
    var sourceFiles = projectService.GetSourceFiles(projectPath);
    Assert(sourceFiles.Any(x => Path.GetExtension(x).Equals(".ino", StringComparison.OrdinalIgnoreCase)), "New ESP8266 project creates an INO sketch");
    var tree = projectService.BuildTree(projectPath);
    Assert(tree.IsDirectory && tree.Children.Count > 0, "Project explorer tree can be built");
}
finally
{
    try { if (Directory.Exists(temporaryRoot)) Directory.Delete(temporaryRoot, recursive: true); } catch { }
}

Console.WriteLine("All MikroIDE smoke tests passed. No board hardware or firmware upload was tested.");
