using System.IO;
using MikroIDE.Models;

namespace MikroIDE.Services;

public sealed class ProjectService
{
    private static readonly HashSet<string> SourceExtensions = new(StringComparer.OrdinalIgnoreCase) { ".ino", ".cpp", ".c", ".h", ".hpp" };

    public string CreateProject(string rootFolder, string projectName, string template = "ESP8266")
    {
        var safeName = MakeSafeName(projectName);
        var projectPath = Path.Combine(rootFolder, safeName);
        Directory.CreateDirectory(projectPath);
        var fileName = template.Equals("C++", StringComparison.OrdinalIgnoreCase) ? "main.cpp" : safeName + ".ino";
        var content = template.Equals("C++", StringComparison.OrdinalIgnoreCase)
            ? "#include <iostream>\n\nint main()\n{\n    return 0;\n}\n"
            : "#include <Arduino.h>\n\nvoid setup()\n{\n    Serial.begin(115200);\n    pinMode(LED_BUILTIN, OUTPUT);\n}\n\nvoid loop()\n{\n    digitalWrite(LED_BUILTIN, LOW);\n    delay(500);\n    digitalWrite(LED_BUILTIN, HIGH);\n    delay(500);\n}\n";
        File.WriteAllText(Path.Combine(projectPath, fileName), content);
        Directory.CreateDirectory(Path.Combine(projectPath, "include"));
        Directory.CreateDirectory(Path.Combine(projectPath, "src"));
        Directory.CreateDirectory(Path.Combine(projectPath, "data"));
        Directory.CreateDirectory(Path.Combine(projectPath, "build"));
        File.WriteAllText(Path.Combine(projectPath, "mikroide.project.json"), "{\n  \"name\": \"" + safeName + "\",\n  \"schemaVersion\": 1,\n  \"createdBy\": \"MikroIDE\"\n}\n");
        return projectPath;
    }

    public IReadOnlyList<string> GetSourceFiles(string projectPath) => Directory.Exists(projectPath)
        ? Directory.EnumerateFiles(projectPath, "*.*", SearchOption.AllDirectories)
            .Where(p => SourceExtensions.Contains(Path.GetExtension(p)) && !p.Contains(Path.DirectorySeparatorChar + "build" + Path.DirectorySeparatorChar))
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToArray()
        : Array.Empty<string>();

    public ProjectNode BuildTree(string projectPath)
    {
        var root = new ProjectNode { Name = Path.GetFileName(projectPath), FullPath = projectPath, IsDirectory = true };
        AddChildren(root);
        return root;
        static void AddChildren(ProjectNode parent)
        {
            if (!Directory.Exists(parent.FullPath)) return;
            foreach (var directory in Directory.EnumerateDirectories(parent.FullPath).Where(p => !Path.GetFileName(p).Equals(".git", StringComparison.OrdinalIgnoreCase) && !Path.GetFileName(p).Equals("build", StringComparison.OrdinalIgnoreCase)).OrderBy(p => p))
            {
                var child = new ProjectNode { Name = Path.GetFileName(directory), FullPath = directory, IsDirectory = true };
                parent.Children.Add(child); AddChildren(child);
            }
            foreach (var file in Directory.EnumerateFiles(parent.FullPath).OrderBy(p => p))
                parent.Children.Add(new ProjectNode { Name = Path.GetFileName(file), FullPath = file, IsDirectory = false });
        }
    }

    public static string MakeSafeName(string input)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string(input.Trim().Select(c => invalid.Contains(c) || char.IsWhiteSpace(c) ? '_' : c).ToArray());
        return string.IsNullOrWhiteSpace(cleaned) ? "MikroProject" : cleaned;
    }
}
