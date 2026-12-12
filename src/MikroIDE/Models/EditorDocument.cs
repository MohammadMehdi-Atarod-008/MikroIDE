using System.IO;
using MikroIDE.Models;

namespace MikroIDE.Models;

public sealed class EditorDocument : ObservableObject
{
    private string _content;
    private bool _isDirty;
    public string FilePath { get; }
    public string Title => Path.GetFileName(FilePath);
    public string Extension => Path.GetExtension(FilePath).ToLowerInvariant();
    public string Content { get => _content; set { if (SetProperty(ref _content, value)) { IsDirty = true; } } }
    public bool IsDirty { get => _isDirty; set { if (SetProperty(ref _isDirty, value)) OnPropertyChanged(nameof(DisplayTitle)); } }
    public string DisplayTitle => IsDirty ? Title + " •" : Title;
    public EditorDocument(string filePath, string content) { FilePath = filePath; _content = content; }
    public void MarkSaved() { IsDirty = false; }
}
