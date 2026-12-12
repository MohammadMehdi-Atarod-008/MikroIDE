using System.Windows;
using MikroIDE.Services;

namespace MikroIDE;

public partial class App : Application
{
    public static SettingsService Settings { get; private set; } = null!;
    public static LocalDatabase Database { get; private set; } = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        Settings = new SettingsService();
        await Settings.LoadAsync();
        Database = new LocalDatabase();
        await Database.InitializeAsync();
        LocalizationService.Instance.SetLanguage(Settings.Current.Language);
        ThemeService.Apply(Settings.Current.Theme);
        var mainWindow = new Views.MainWindow();
        MainWindow = mainWindow;
        mainWindow.Show();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        try
        {
            if (Settings is not null) await Settings.SaveAsync();
            if (Database is not null) await Database.DisposeAsync();
        }
        catch { /* shutdown must not be blocked by persistence failures */ }
        base.OnExit(e);
    }
}
