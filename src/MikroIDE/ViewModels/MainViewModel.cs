using System.IO;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Windows;
using Microsoft.Win32;
using MikroIDE.Commands;
using MikroIDE.Models;
using MikroIDE.Services;

namespace MikroIDE.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly ProjectService _projectService = new();
    private readonly ProcessRunner _processRunner = new();
    private readonly ArduinoCliService _arduino;
    private readonly SerialService _serial = new();
    private string? _currentProjectPath;
    private EditorDocument? _selectedDocument;
    private BoardProfile _selectedBoard = BoardProfile.All[0];
    private string? _selectedPort;
    private string _outputText = "MikroIDE ready.\n";
    private string _serialText = "";
    private string _statusText = "Ready";
    private bool _isBusy;
    private string _serialSendText = "";
    private bool _serialAutoScroll = true;
    private bool _serialTimestamp;
    private int _selectedBaud = 115200;

    public ObservableCollection<EditorDocument> Documents { get; } = new();
    public ObservableCollection<ProjectNode> ProjectTree { get; } = new();
    public ObservableCollection<BoardProfile> Boards { get; } = new(BoardProfile.All);
    public ObservableCollection<string> Ports { get; } = new();
    public ObservableCollection<int> BaudRates { get; } = new(new[] { 9600, 19200, 38400, 57600, 74880, 115200, 230400, 460800, 921600 });

    public string? CurrentProjectPath { get => _currentProjectPath; private set { if (SetProperty(ref _currentProjectPath, value)) { OnPropertyChanged(nameof(ProjectName)); RefreshCommandStates(); } } }
    public string ProjectName => string.IsNullOrWhiteSpace(CurrentProjectPath) ? LocalizationService.Instance["NoProject"] : Path.GetFileName(CurrentProjectPath);
    public EditorDocument? SelectedDocument { get => _selectedDocument; set { if (SetProperty(ref _selectedDocument, value)) RefreshCommandStates(); } }
    public BoardProfile SelectedBoard { get => _selectedBoard; set => SetProperty(ref _selectedBoard, value); }
    public string? SelectedPort { get => _selectedPort; set { if (SetProperty(ref _selectedPort, value)) RefreshCommandStates(); } }
    public string OutputText { get => _outputText; set => SetProperty(ref _outputText, value); }
    public string SerialText { get => _serialText; set => SetProperty(ref _serialText, value); }
    public string StatusText { get => _statusText; set => SetProperty(ref _statusText, value); }
    public bool IsBusy { get => _isBusy; set { if (SetProperty(ref _isBusy, value)) RefreshCommandStates(); } }
    public string SerialSendText { get => _serialSendText; set { if (SetProperty(ref _serialSendText, value)) SendSerialCommand.NotifyCanExecuteChanged(); } }
    public bool SerialAutoScroll { get => _serialAutoScroll; set => SetProperty(ref _serialAutoScroll, value); }
    public bool SerialTimestamp { get => _serialTimestamp; set => SetProperty(ref _serialTimestamp, value); }
    public int SelectedBaud { get => _selectedBaud; set => SetProperty(ref _selectedBaud, value); }
    public FlowDirection UiFlowDirection => LocalizationService.Instance.FlowDirection;

    public RelayCommand NewProjectCommand { get; }
    public RelayCommand OpenProjectCommand { get; }
    public RelayCommand OpenFileCommand { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand SaveAllCommand { get; }
    public RelayCommand ToggleLanguageCommand { get; }
    public RelayCommand ToggleThemeCommand { get; }
    public RelayCommand RefreshPortsCommand { get; }
    public RelayCommand ConnectSerialCommand { get; }
    public RelayCommand DisconnectSerialCommand { get; }
    public RelayCommand SendSerialCommand { get; }
    public RelayCommand ClearSerialCommand { get; }
    public AsyncRelayCommand VerifyCommand { get; }
    public AsyncRelayCommand UploadCommand { get; }
    public RelayCommand CancelCommand { get; }

    public bool IsSerialConnected => _serial.IsOpen;

    public MainViewModel()
    {
        _arduino = new ArduinoCliService(_processRunner, App.Settings);
        NewProjectCommand = new RelayCommand(CreateNewProject);
        OpenProjectCommand = new RelayCommand(OpenProject);
        OpenFileCommand = new RelayCommand(OpenFile);
        SaveCommand = new RelayCommand(SaveActiveDocument, () => SelectedDocument is not null);
        SaveAllCommand = new RelayCommand(SaveAll, () => Documents.Count > 0);
        ToggleLanguageCommand = new RelayCommand(ToggleLanguage);
        ToggleThemeCommand = new RelayCommand(ToggleTheme);
        RefreshPortsCommand = new RelayCommand(RefreshPorts);
        ConnectSerialCommand = new RelayCommand(ConnectSerial, () => !IsSerialConnected && !string.IsNullOrWhiteSpace(SelectedPort));
        DisconnectSerialCommand = new RelayCommand(DisconnectSerial, () => IsSerialConnected);
        SendSerialCommand = new RelayCommand(SendSerial, () => IsSerialConnected && !string.IsNullOrEmpty(SerialSendText));
        ClearSerialCommand = new RelayCommand(() => SerialText = string.Empty);
        VerifyCommand = new AsyncRelayCommand(BuildAsync, () => !IsBusy && !string.IsNullOrWhiteSpace(CurrentProjectPath));
        UploadCommand = new AsyncRelayCommand(UploadAsync, () => !IsBusy && !string.IsNullOrWhiteSpace(CurrentProjectPath));
        CancelCommand = new RelayCommand(() => { VerifyCommand.Cancel(); UploadCommand.Cancel(); });
        _serial.DataReceived += (_, data) => AppendSerial(data);
        _serial.ErrorReceived += (_, error) => AppendSerial("\n[Serial error] " + error + "\n");
        RefreshPorts();
        LocalizationService.Instance.PropertyChanged += (_, e) => { if (e.PropertyName is "FlowDirection" or "Item[]") { OnPropertyChanged(nameof(UiFlowDirection)); OnPropertyChanged(nameof(ProjectName)); } };
    }

    private void RefreshCommandStates()
    {
        SaveCommand.NotifyCanExecuteChanged(); SaveAllCommand.NotifyCanExecuteChanged(); VerifyCommand.NotifyCanExecuteChanged();
        UploadCommand.NotifyCanExecuteChanged(); ConnectSerialCommand.NotifyCanExecuteChanged(); DisconnectSerialCommand.NotifyCanExecuteChanged();
        SendSerialCommand.NotifyCanExecuteChanged();
    }

    private void CreateNewProject()
    {
        var picker = new OpenFolderDialog { Title = LocalizationService.Instance["SelectProjectFolder"], InitialDirectory = App.Settings.Current.WorkspacePath, Multiselect = false };
        if (picker.ShowDialog() != true) return;
        try
        {
            var parent = picker.FolderName;
            var baseName = "MyFirstProject";
            var name = baseName; var suffix = 1;
            while (Directory.Exists(Path.Combine(parent, name))) name = baseName + "_" + (++suffix);
            var path = _projectService.CreateProject(parent, name, SelectedBoard.Family == "ESP8266" ? "ESP8266" : "Arduino");
            LoadProject(path);
            AppendOutput($"[{DateTime.Now:T}] {LocalizationService.Instance["ProjectCreated"]}: {path}\n");
        }
        catch (Exception ex) { AppendOutput("[ERROR] " + ex.Message + "\n"); }
    }

    private void OpenProject()
    {
        var picker = new OpenFolderDialog { Title = LocalizationService.Instance["SelectProjectToOpen"], InitialDirectory = App.Settings.Current.WorkspacePath, Multiselect = false };
        if (picker.ShowDialog() != true) return;
        try { LoadProject(picker.FolderName); }
        catch (Exception ex) { AppendOutput("[ERROR] " + LocalizationService.Instance["OpenFailed"] + " " + ex.Message + "\n"); }
    }

    private void LoadProject(string path)
    {
        if (!Directory.Exists(path)) throw new DirectoryNotFoundException(path);
        foreach (var doc in Documents.Where(d => d.IsDirty).ToArray())
        {
            var answer = MessageBox.Show($"Save changes to {doc.Title}?", "MikroIDE", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            if (answer == MessageBoxResult.Cancel) return;
            if (answer == MessageBoxResult.Yes) SaveDocument(doc);
        }
        Documents.Clear(); ProjectTree.Clear(); CurrentProjectPath = path;
        ProjectTree.Add(_projectService.BuildTree(path));
        var files = _projectService.GetSourceFiles(path);
        foreach (var file in files) AddDocument(file);
        SelectedDocument = Documents.FirstOrDefault(d => d.Extension == ".ino") ?? Documents.FirstOrDefault();
        _ = App.Database.AddRecentProjectAsync(path);
        AppendOutput($"[{DateTime.Now:T}] {LocalizationService.Instance["ProjectOpened"]}: {path}\n");
        StatusText = LocalizationService.Instance["Ready"];
    }

    private void OpenFile()
    {
        var dialog = new OpenFileDialog { Filter = "Source files|*.ino;*.cpp;*.c;*.h;*.hpp|All files|*.*", Multiselect = false };
        if (dialog.ShowDialog() == true) { AddDocument(dialog.FileName); SelectedDocument = Documents.FirstOrDefault(d => d.FilePath == dialog.FileName); }
    }

    public void OpenDocument(string path)
    {
        if (Directory.Exists(path)) return;
        AddDocument(path); SelectedDocument = Documents.FirstOrDefault(d => string.Equals(d.FilePath, path, StringComparison.OrdinalIgnoreCase));
    }

    private void AddDocument(string path)
    {
        var existing = Documents.FirstOrDefault(d => string.Equals(d.FilePath, path, StringComparison.OrdinalIgnoreCase));
        if (existing is not null) { SelectedDocument = existing; return; }
        var content = File.ReadAllText(path);
        var doc = new EditorDocument(path, content);
        Documents.Add(doc); SelectedDocument = doc;
    }

    private void SaveActiveDocument() { if (SelectedDocument is not null) SaveDocument(SelectedDocument); }
    private void SaveAll() { foreach (var doc in Documents) SaveDocument(doc); }
    private static void SaveDocument(EditorDocument document)
    {
        var directory = Path.GetDirectoryName(document.FilePath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        File.WriteAllText(document.FilePath, document.Content);
        document.MarkSaved();
    }

    private async Task BuildAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(CurrentProjectPath)) return;
        if (!IsExecutableAvailable(_arduino.Executable))
        { AppendOutput(LocalizationService.Instance["CliMissing"] + "\n"); StatusText = "Arduino CLI missing"; return; }
        SaveAll(); IsBusy = true; StatusText = LocalizationService.Instance["BuildStarted"]; OutputText = "";
        AppendOutput($"> arduino-cli compile --fqbn {SelectedBoard.Fqbn}\n");
        try
        {
            var result = await _arduino.CompileAsync(CurrentProjectPath, SelectedBoard, (line, isError) => AppendOutput(line + "\n"), ct);
            var artifacts = Directory.Exists(Path.Combine(CurrentProjectPath, "build"))
                ? Directory.EnumerateFiles(Path.Combine(CurrentProjectPath, "build"), "*.*", SearchOption.AllDirectories).Where(f => new[] { ".bin", ".elf", ".hex" }.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase)).ToArray()
                : Array.Empty<string>();
            var size = artifacts.Sum(f => new FileInfo(f).Length);
            AppendOutput($"\n{LocalizationService.Instance["BuildTime"]}: {result.Duration.TotalSeconds:F2}s\n");
            if (artifacts.Length > 0) AppendOutput($"{LocalizationService.Instance["FirmwareSize"]}: {FormatBytes(size)}\n" + string.Join("\n", artifacts) + "\n");
            StatusText = result.Success ? LocalizationService.Instance["BuildSucceeded"] : LocalizationService.Instance["BuildFailed"];
            AppendOutput(result.Success ? "\n[OK] " + StatusText + "\n" : "\n[FAILED] " + StatusText + $" (exit {result.ExitCode})\n");
        }
        catch (OperationCanceledException) { AppendOutput("\n" + LocalizationService.Instance["RunCancelled"] + "\n"); StatusText = "Cancelled"; }
        catch (Exception ex) { AppendOutput("\n[ERROR] " + ex.Message + "\n"); StatusText = LocalizationService.Instance["BuildFailed"]; }
        finally { IsBusy = false; }
    }

    private async Task UploadAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(CurrentProjectPath)) return;
        if (string.IsNullOrWhiteSpace(SelectedPort)) { AppendOutput(LocalizationService.Instance["SelectPort"] + "\n"); return; }
        SaveAll(); IsBusy = true; StatusText = LocalizationService.Instance["UploadStarted"];
        AppendOutput($"> arduino-cli upload --fqbn {SelectedBoard.Fqbn} --port {SelectedPort}\n");
        try
        {
            var result = await _arduino.UploadAsync(CurrentProjectPath, SelectedBoard, SelectedPort, (line, isError) => AppendOutput(line + "\n"), ct);
            StatusText = result.Success ? LocalizationService.Instance["UploadSucceeded"] : LocalizationService.Instance["UploadFailed"];
            AppendOutput(result.Success ? "\n[OK] " + StatusText + "\n" : "\n[FAILED] " + StatusText + $" (exit {result.ExitCode})\n");
        }
        catch (OperationCanceledException) { AppendOutput("\n" + LocalizationService.Instance["RunCancelled"] + "\n"); }
        catch (Exception ex) { AppendOutput("\n[ERROR] " + ex.Message + "\n"); StatusText = LocalizationService.Instance["UploadFailed"]; }
        finally { IsBusy = false; }
    }

    private static string ResolveExecutable(string executable) => Path.IsPathRooted(executable) ? executable : Path.Combine(AppContext.BaseDirectory, executable);
    private static bool IsExecutableAvailable(string executable)
    {
        if (Path.IsPathRooted(executable) || executable.Contains(Path.DirectorySeparatorChar) || executable.Contains(Path.AltDirectorySeparatorChar))
            return File.Exists(executable) || File.Exists(Path.Combine(AppContext.BaseDirectory, executable));
        var pathEntries = (Environment.GetEnvironmentVariable("PATH") ?? string.Empty).Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
        return pathEntries.Any(directory => File.Exists(Path.Combine(directory.Trim('"'), executable))) || File.Exists(Path.Combine(AppContext.BaseDirectory, executable));
    }
    private static string FormatBytes(long bytes) => bytes >= 1024 * 1024 ? $"{bytes / 1024d / 1024d:F2} MB" : bytes >= 1024 ? $"{bytes / 1024d:F1} KB" : $"{bytes} B";
    private void AppendOutput(string text) => Application.Current.Dispatcher.InvokeAsync(() => OutputText += text);

    public void RefreshPorts()
    {
        var previous = SelectedPort;
        Ports.Clear();
        try
        {
            foreach (var port in SerialPort.GetPortNames().OrderBy(x => x, StringComparer.OrdinalIgnoreCase)) Ports.Add(port);
        }
        catch (Exception ex) { AppendOutput("[Serial discovery error] " + ex.Message + "\n"); }
        SelectedPort = previous is not null && Ports.Contains(previous) ? previous : Ports.FirstOrDefault();
        StatusText = Ports.Count == 0 ? "No COM port" : $"{Ports.Count} COM port(s)";
        RefreshCommandStates();
    }

    private void ConnectSerial()
    {
        if (string.IsNullOrWhiteSpace(SelectedPort)) return;
        try { _serial.Open(SelectedPort, SelectedBaud); OnPropertyChanged(nameof(IsSerialConnected)); StatusText = $"Serial connected: {SelectedPort} @ {SelectedBaud}"; }
        catch (Exception ex) { AppendSerial("[ERROR] " + ex.Message + "\n"); }
        RefreshCommandStates();
    }
    private void DisconnectSerial() { _serial.Close(); OnPropertyChanged(nameof(IsSerialConnected)); StatusText = "Serial disconnected"; RefreshCommandStates(); }
    private void SendSerial()
    {
        try { _serial.SendText(SerialSendText + "\r\n"); AppendSerial("[TX] " + SerialSendText + "\n"); SerialSendText = ""; }
        catch (Exception ex) { AppendSerial("[ERROR] " + ex.Message + "\n"); }
    }
    private void AppendSerial(string text)
    {
        var rendered = SerialTimestamp ? $"[{DateTime.Now:HH:mm:ss.fff}] {text}" : text;
        Application.Current.Dispatcher.InvokeAsync(() => SerialText += rendered);
    }
    private void ToggleLanguage()
    {
        var language = App.Settings.Current.Language == "fa" ? "en" : "fa";
        App.Settings.Current.Language = language; LocalizationService.Instance.SetLanguage(language);
        _ = App.Settings.SaveAsync();
    }
    private void ToggleTheme()
    {
        App.Settings.Current.Theme = App.Settings.Current.Theme == "Dark" ? "Light" : "Dark";
        ThemeService.Apply(App.Settings.Current.Theme); _ = App.Settings.SaveAsync();
    }

    public async Task<ProcessRunResult> RunCliAsync(IEnumerable<string> arguments, Action<string, bool>? output, CancellationToken ct) =>
        await _processRunner.RunAsync(_arduino.Executable, arguments, null, output, ct);

    public string ArduinoCliPath => _arduino.Executable;
    public bool IsArduinoCliConfigured => IsExecutableAvailable(_arduino.Executable);

    public bool TrySavePendingChanges()
    {
        var dirty = Documents.Where(d => d.IsDirty).ToArray();
        if (dirty.Length == 0) return true;
        var choice = MessageBox.Show($"There are {dirty.Length} unsaved file(s). Save all before closing?", "MikroIDE", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
        if (choice == MessageBoxResult.Cancel) return false;
        if (choice == MessageBoxResult.Yes) SaveAll();
        return true;
    }

    public void Dispose() => _serial.Dispose();
}
