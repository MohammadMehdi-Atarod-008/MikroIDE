using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using MikroIDE.Services;

namespace MikroIDE.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        var settings = App.Settings.Current;
        LanguageBox.SelectedIndex = settings.Language == "en" ? 1 : 0;
        ThemeBox.SelectedIndex = settings.Theme == "Light" ? 1 : 0;
        CliPathBox.Text = settings.ArduinoCliPath; EsptoolPathBox.Text = settings.EsptoolPath;
        WorkspaceBox.Text = settings.WorkspacePath; ToolchainBox.Text = settings.ToolchainPath; LibraryBox.Text = settings.LibraryPath;
    }
    private void BrowseCli_Click(object sender, RoutedEventArgs e) => BrowseFile(CliPathBox, "Executable|*.exe|All files|*.*");
    private void BrowseEsptool_Click(object sender, RoutedEventArgs e) => BrowseFile(EsptoolPathBox, "Executable|*.exe|All files|*.*");
    private void BrowseFile(TextBox target, string filter)
    {
        var dialog = new OpenFileDialog { Filter = filter, CheckFileExists = true };
        if (dialog.ShowDialog() == true) target.Text = dialog.FileName;
    }
    private void BrowseWorkspace_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Select Workspace folder", Multiselect = false };
        if (dialog.ShowDialog() == true) WorkspaceBox.Text = dialog.FolderName;
    }
    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        var settings = App.Settings.Current;
        settings.Language = (LanguageBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "fa";
        settings.Theme = (ThemeBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Dark";
        settings.ArduinoCliPath = CliPathBox.Text.Trim(); settings.EsptoolPath = EsptoolPathBox.Text.Trim();
        settings.WorkspacePath = WorkspaceBox.Text.Trim(); settings.ToolchainPath = ToolchainBox.Text.Trim(); settings.LibraryPath = LibraryBox.Text.Trim();
        try
        {
            await App.Settings.SaveAsync(); LocalizationService.Instance.SetLanguage(settings.Language); ThemeService.Apply(settings.Theme);
            DialogResult = true; Close();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Settings", MessageBoxButton.OK, MessageBoxImage.Error); }
    }
    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
}
