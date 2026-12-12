using System.Windows;
using MikroIDE.ViewModels;

namespace MikroIDE.Views;

public partial class LibraryManagerWindow : Window
{
    private readonly MainViewModel _vm;
    public LibraryManagerWindow(MainViewModel vm) { InitializeComponent(); _vm = vm; }
    private async Task RunAsync(IEnumerable<string> args)
    {
        ResultBox.Clear();
        try
        {
            var result = await _vm.RunCliAsync(args, (line, isError) => Dispatcher.InvokeAsync(() => ResultBox.AppendText(line + Environment.NewLine)), CancellationToken.None);
            ResultBox.AppendText($"\nExit code: {result.ExitCode}\nElapsed: {result.Duration.TotalSeconds:F2}s\n");
        }
        catch (Exception ex) { ResultBox.AppendText("[ERROR] " + ex.Message); }
    }
    private async void Search_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(SearchBox.Text)) return;
        await RunAsync(new[] { "lib", "search", SearchBox.Text.Trim() });
    }
    private async void Install_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(SearchBox.Text)) return;
        await RunAsync(new[] { "lib", "install", SearchBox.Text.Trim() });
    }
    private async void Uninstall_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(SearchBox.Text)) return;
        if (MessageBox.Show($"Uninstall library '{SearchBox.Text}'?", "MikroIDE", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        await RunAsync(new[] { "lib", "uninstall", SearchBox.Text.Trim() });
    }
    private async void List_Click(object sender, RoutedEventArgs e) => await RunAsync(new[] { "lib", "list" });
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
