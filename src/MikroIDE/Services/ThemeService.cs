using System.Windows;
using System.Windows.Media;

namespace MikroIDE.Services;

public static class ThemeService
{
    public static void Apply(string theme)
    {
        if (Application.Current is null) return;
        var dark = !theme.Equals("Light", StringComparison.OrdinalIgnoreCase);
        var values = dark
            ? new (string, string)[] { ("AppBackground", "#10151D"), ("PanelBackground", "#171F2B"), ("PanelAltBackground", "#1D2735"), ("BorderBrush", "#2A3646"), ("PrimaryText", "#E8EEF6"), ("SecondaryText", "#9AA9BA"), ("AccentBrush", "#36B7A2"), ("EditorBackground", "#0D1219"), ("ComboBoxBackground", "#202B39"), ("ComboBoxPopupBackground", "#1B2634"), ("ComboBoxHoverBackground", "#2B3B4D"), ("ComboBoxSelectedBackground", "#145B53"), ("ComboBoxSelectedForeground", "#FFFFFF") }
            : new (string, string)[] { ("AppBackground", "#F1F4F8"), ("PanelBackground", "#FFFFFF"), ("PanelAltBackground", "#E6ECF3"), ("BorderBrush", "#CAD4E0"), ("PrimaryText", "#192434"), ("SecondaryText", "#5C6B7C"), ("AccentBrush", "#087E70"), ("EditorBackground", "#FBFCFE"), ("ComboBoxBackground", "#FFFFFF"), ("ComboBoxPopupBackground", "#FFFFFF"), ("ComboBoxHoverBackground", "#E5F4F1"), ("ComboBoxSelectedBackground", "#087E70"), ("ComboBoxSelectedForeground", "#FFFFFF") };
        foreach (var (key, hex) in values)
        {
            var color = (Color)ColorConverter.ConvertFromString(hex);
            Application.Current.Resources[key] = new SolidColorBrush(color);
        }
    }
}
