using System.Collections.ObjectModel;

namespace MikroIDE.Models;

public sealed class ProjectNode
{
    public string Name { get; init; } = "";
    public string FullPath { get; init; } = "";
    public bool IsDirectory { get; init; }
    public ObservableCollection<ProjectNode> Children { get; } = new();
}
