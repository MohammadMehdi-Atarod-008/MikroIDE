using System.ComponentModel;
using System.Windows;
using MikroIDE.Models;
using MikroIDE.ViewModels;

namespace MikroIDE.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        DataContext = _viewModel;
        Closing += OnClosing;
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (!_viewModel.TrySavePendingChanges()) { e.Cancel = true; return; }
        _viewModel.Dispose();
    }

    private void ProjectTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is ProjectNode node && !node.IsDirectory) _viewModel.OpenDocument(node.FullPath);
    }

    private void Libraries_Click(object sender, RoutedEventArgs e)
    {
        var window = new LibraryManagerWindow(_viewModel) { Owner = this };
        window.ShowDialog();
    }

    private void Tools_Click(object sender, RoutedEventArgs e)
    {
        var window = new ToolchainManagerWindow(_viewModel) { Owner = this };
        window.ShowDialog();
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var window = new SettingsWindow { Owner = this };
        window.ShowDialog();
    }

    private void SerialOutput_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        if (_viewModel.SerialAutoScroll && sender is System.Windows.Controls.TextBox box) box.ScrollToEnd();
    }
}
