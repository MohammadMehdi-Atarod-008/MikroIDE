using System.Windows;
using MikroIDE.ViewModels;

namespace MikroIDE.Views;

public partial class ToolchainManagerWindow : Window
{
    private readonly MainViewModel _vm;
    public ToolchainManagerWindow(MainViewModel vm) { InitializeComponent(); _vm = vm; }

    private async Task RunAsync(IEnumerable<string> args)
    {
        OutputBox.Clear();
        try
        {
            var result = await _vm.RunCliAsync(args, (line, isError) => Dispatcher.InvokeAsync(() => OutputBox.AppendText(line + Environment.NewLine)), CancellationToken.None);
            OutputBox.AppendText($"\nExit code: {result.ExitCode} | {result.Duration.TotalSeconds:F1}s\n");
        }
        catch (Exception ex) { OutputBox.AppendText("[ERROR] " + ex.Message); }
    }

    private async void SaveUrls_Click(object sender, RoutedEventArgs e)
    {
        var urls = UrlBox.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (urls.Length == 0) return;
        OutputBox.Clear();
        foreach (var url in urls)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            { OutputBox.AppendText("Skipped invalid/non-HTTPS URL: " + url + "\n"); continue; }
            await RunAsync(new[] { "config", "add", "board_manager.additional_urls", url });
        }
        OutputBox.AppendText("\nRestart index update after URLs are saved.\n");
    }
    private async void UpdateIndexes_Click(object sender, RoutedEventArgs e) => await RunAsync(new[] { "core", "update-index" });
    private async void ListCores_Click(object sender, RoutedEventArgs e) => await RunAsync(new[] { "core", "list" });
    private async void InstallEsp8266_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Download and install the ESP8266 board core now?", "MikroIDE", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            await RunAsync(new[] { "core", "install", "esp8266:esp8266" });
    }
    private async void InstallEsp32_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Download and install the ESP32 board core now?", "MikroIDE", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            await RunAsync(new[] { "core", "install", "esp32:esp32" });
    }
    private async void InstallAvr_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Download and install the Arduino AVR core now?", "MikroIDE", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            await RunAsync(new[] { "core", "install", "arduino:avr" });
    }
    private async void InstallPico_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Download and install the Raspberry Pi Pico core now? This uses the community Philhower core.", "MikroIDE", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            await RunAsync(new[] { "core", "install", "rp2040:rp2040" });
    }
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
