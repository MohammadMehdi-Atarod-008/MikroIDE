using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Highlighting;
using System.Windows;

namespace MikroIDE.Controls;

public static class EditorBinding
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.RegisterAttached(
        "Text", typeof(string), typeof(EditorBinding), new FrameworkPropertyMetadata(string.Empty,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnTextChanged));

    private static readonly DependencyProperty IsHookedProperty = DependencyProperty.RegisterAttached(
        "IsHooked", typeof(bool), typeof(EditorBinding), new PropertyMetadata(false));

    public static string GetText(DependencyObject obj) => (string)obj.GetValue(TextProperty);
    public static void SetText(DependencyObject obj, string value) => obj.SetValue(TextProperty, value);

    private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not TextEditor editor) return;
        var newText = e.NewValue as string ?? string.Empty;
        if (!string.Equals(editor.Text, newText, StringComparison.Ordinal)) editor.Text = newText;
        if (!editor.IsLoaded)
        {
            editor.Loaded -= EditorOnLoaded;
            editor.Loaded += EditorOnLoaded;
        }
        else AttachEditor(editor);
    }

    private static void EditorOnLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is not TextEditor editor) return;
        editor.Loaded -= EditorOnLoaded;
        AttachEditor(editor);
    }

    private static void AttachEditor(TextEditor editor)
    {
        if ((bool)editor.GetValue(IsHookedProperty)) return;
        editor.SetValue(IsHookedProperty, true);
        editor.TextChanged += (_, _) => editor.SetCurrentValue(TextProperty, editor.Text);
        editor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinition("C++");
    }
}
