using System.ComponentModel;
using System.Globalization;
using System.Windows;

namespace MikroIDE.Services;

public sealed class LocalizationService : INotifyPropertyChanged
{
    public static LocalizationService Instance { get; } = new();
    private string _language = "fa";
    public string Language => _language;
    public FlowDirection FlowDirection => _language == "fa" ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
    private static readonly Dictionary<string, string> Fa = new()
    {
        ["AppTitle"] = "MikroIDE | محیط برنامه‌نویسی میکروکنترلر",
        ["NewProject"] = "پروژه جدید", ["OpenProject"] = "باز کردن پروژه", ["OpenFile"] = "باز کردن فایل", ["Save"] = "ذخیره",
        ["SaveAll"] = "ذخیره همه", ["Verify"] = "کامپایل / بررسی", ["Upload"] = "آپلود", ["Libraries"] = "کتابخانه‌ها",
        ["Tools"] = "ابزارها", ["Settings"] = "تنظیمات", ["ProjectExplorer"] = "کاوشگر پروژه", ["Output"] = "خروجی",
        ["SerialMonitor"] = "مانیتور سریال", ["Diagnostics"] = "عیب‌یابی", ["Board"] = "برد", ["Port"] = "پورت",
        ["Refresh"] = "تازه‌سازی", ["Ready"] = "آماده", ["NoProject"] = "پروژه‌ای باز نیست", ["SelectProjectFolder"] = "پوشه پروژه را انتخاب کنید",
        ["SelectProjectToOpen"] = "پوشه پروژه برای باز کردن را انتخاب کنید", ["ProjectCreated"] = "پروژه ساخته شد", ["ProjectOpened"] = "پروژه باز شد",
        ["BuildStarted"] = "کامپایل شروع شد...", ["BuildSucceeded"] = "کامپایل با موفقیت انجام شد", ["BuildFailed"] = "کامپایل ناموفق بود",
        ["UploadStarted"] = "آپلود شروع شد...", ["UploadSucceeded"] = "آپلود با موفقیت انجام شد", ["UploadFailed"] = "آپلود ناموفق بود",
        ["SelectPort"] = "ابتدا پورت COM را انتخاب کنید.", ["SelectBoard"] = "ابتدا برد را انتخاب کنید.", ["CliMissing"] = "Arduino CLI پیدا نشد. مسیر آن را در تنظیمات وارد کنید.",
        ["NoDocuments"] = "یک پروژه باز کنید یا فایل جدید بسازید.", ["Language"] = "زبان", ["Theme"] = "پوسته", ["Dark"] = "تیره", ["Light"] = "روشن",
        ["Connected"] = "متصل", ["Disconnected"] = "قطع", ["Send"] = "ارسال", ["Clear"] = "پاک کردن", ["Baud"] = "نرخ ارسال",
        ["AutoScroll"] = "پیمایش خودکار", ["Timestamp"] = "زمان", ["Search"] = "جست‌وجو", ["Install"] = "نصب", ["Uninstall"] = "حذف",
        ["LibraryName"] = "نام کتابخانه", ["Status"] = "وضعیت", ["Toolchain"] = "مدیریت ابزارها", ["ArduinoCli"] = "مسیر Arduino CLI",
        ["Esptool"] = "مسیر esptool", ["Workspace"] = "مسیر Workspace", ["Browse"] = "انتخاب...", ["Apply"] = "اعمال", ["Cancel"] = "انصراف",
        ["Close"] = "بستن", ["SaveSettings"] = "ذخیره تنظیمات", ["NoLibraryResults"] = "نتیجه‌ای برای نمایش وجود ندارد.",
        ["BuildTime"] = "زمان ساخت", ["FirmwareSize"] = "حجم خروجی", ["Line"] = "خط", ["Error"] = "خطا", ["Warning"] = "هشدار",
        ["FirmwareOutput"] = "خروجی Firmware", ["Project"] = "پروژه", ["Welcome"] = "به MikroIDE خوش آمدید", ["WelcomeHint"] = "یک پروژه باز کنید یا از پروژه جدید شروع کنید.",
        ["SelectBaud"] = "نرخ سریال", ["Connect"] = "اتصال", ["Disconnect"] = "قطع اتصال", ["SendHex"] = "ارسال HEX", ["LineEnding"] = "پایان خط",
        ["NoSerialData"] = "داده سریال در این بخش نمایش داده می‌شود.", ["DiagnosticsHint"] = "وضعیت ابزارهای ضروری و پورت‌های سریال را بررسی کنید.",
        ["ArduinoCliNotFound"] = "Arduino CLI در دسترس نیست", ["ArduinoCliFound"] = "Arduino CLI شناسایی شد", ["SerialPorts"] = "پورت‌های سریال",
        ["ProjectFiles"] = "فایل‌های پروژه", ["BuildConfig"] = "پیکربندی ساخت", ["Release"] = "Release", ["Debug"] = "Debug",
        ["RunCancelled"] = "عملیات لغو شد.", ["OpenFailed"] = "باز کردن پروژه ناموفق بود.", ["CreateFailed"] = "ساخت پروژه ناموفق بود."
    };
    private static readonly Dictionary<string, string> En = new()
    {
        ["AppTitle"] = "MikroIDE | Microcontroller Development Environment",
        ["NewProject"] = "New Project", ["OpenProject"] = "Open Project", ["OpenFile"] = "Open File", ["Save"] = "Save",
        ["SaveAll"] = "Save All", ["Verify"] = "Build / Verify", ["Upload"] = "Upload", ["Libraries"] = "Libraries",
        ["Tools"] = "Tools", ["Settings"] = "Settings", ["ProjectExplorer"] = "Project Explorer", ["Output"] = "Output",
        ["SerialMonitor"] = "Serial Monitor", ["Diagnostics"] = "Diagnostics", ["Board"] = "Board", ["Port"] = "Port",
        ["Refresh"] = "Refresh", ["Ready"] = "Ready", ["NoProject"] = "No project open", ["SelectProjectFolder"] = "Select a folder for the project",
        ["SelectProjectToOpen"] = "Select the project folder to open", ["ProjectCreated"] = "Project created", ["ProjectOpened"] = "Project opened",
        ["BuildStarted"] = "Build started...", ["BuildSucceeded"] = "Build completed successfully", ["BuildFailed"] = "Build failed",
        ["UploadStarted"] = "Upload started...", ["UploadSucceeded"] = "Upload completed successfully", ["UploadFailed"] = "Upload failed",
        ["SelectPort"] = "Select a COM port first.", ["SelectBoard"] = "Select a board first.", ["CliMissing"] = "Arduino CLI was not found. Set its path in Settings.",
        ["NoDocuments"] = "Open a project or create a new file.", ["Language"] = "Language", ["Theme"] = "Theme", ["Dark"] = "Dark", ["Light"] = "Light",
        ["Connected"] = "Connected", ["Disconnected"] = "Disconnected", ["Send"] = "Send", ["Clear"] = "Clear", ["Baud"] = "Baud",
        ["AutoScroll"] = "Auto scroll", ["Timestamp"] = "Timestamp", ["Search"] = "Search", ["Install"] = "Install", ["Uninstall"] = "Uninstall",
        ["LibraryName"] = "Library name", ["Status"] = "Status", ["Toolchain"] = "Toolchain Manager", ["ArduinoCli"] = "Arduino CLI path",
        ["Esptool"] = "esptool path", ["Workspace"] = "Workspace path", ["Browse"] = "Browse...", ["Apply"] = "Apply", ["Cancel"] = "Cancel",
        ["Close"] = "Close", ["SaveSettings"] = "Save Settings", ["NoLibraryResults"] = "No results to display.",
        ["BuildTime"] = "Build time", ["FirmwareSize"] = "Output size", ["Line"] = "Line", ["Error"] = "Error", ["Warning"] = "Warning",
        ["FirmwareOutput"] = "Firmware Output", ["Project"] = "Project", ["Welcome"] = "Welcome to MikroIDE", ["WelcomeHint"] = "Open a project or start with a new one.",
        ["SelectBaud"] = "Serial baud", ["Connect"] = "Connect", ["Disconnect"] = "Disconnect", ["SendHex"] = "Send HEX", ["LineEnding"] = "Line ending",
        ["NoSerialData"] = "Serial data will appear here.", ["DiagnosticsHint"] = "Check required toolchains and serial ports.",
        ["ArduinoCliNotFound"] = "Arduino CLI is unavailable", ["ArduinoCliFound"] = "Arduino CLI detected", ["SerialPorts"] = "Serial ports",
        ["ProjectFiles"] = "Project files", ["BuildConfig"] = "Build configuration", ["Release"] = "Release", ["Debug"] = "Debug",
        ["RunCancelled"] = "Operation cancelled.", ["OpenFailed"] = "Could not open project.", ["CreateFailed"] = "Could not create project."
    };
    public string this[string key] => (_language == "fa" ? Fa : En).TryGetValue(key, out var value) ? value : key;
    public event PropertyChangedEventHandler? PropertyChanged;
    public void SetLanguage(string language)
    {
        _language = language.Equals("en", StringComparison.OrdinalIgnoreCase) ? "en" : "fa";
        CultureInfo.CurrentUICulture = new CultureInfo(_language == "fa" ? "fa-IR" : "en-US");
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Language)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FlowDirection)));
    }
}
