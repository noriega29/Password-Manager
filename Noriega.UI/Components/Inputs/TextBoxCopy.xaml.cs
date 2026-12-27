using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Noriega.UI.Common;

namespace Noriega.UI.Components.Inputs;

// Texto de solo lectura con un botón para copiarlo.
public sealed partial class TextBoxCopy : UserControl
{
    private int _copyCount;

    public TextBoxCopy()
    {
        InitializeComponent();
    }

    // Si es delicado, el copiado normal lo deja fuera del historial del portapapeles.
    public bool IsSensitive { get; set; }

    public string Header
    {
        get => InnerBox.Header as string ?? string.Empty;
        set => InnerBox.Header = value;
    }

    public string Text
    {
        get => InnerBox.Text;
        set => InnerBox.Text = value;
    }

    private void CopyButton_Click(object sender, RoutedEventArgs e) => Copy(Text);

    // Ctrl+C sobre el texto seleccionado sigue las mismas reglas que el botón.
    private void InnerBox_CopyingToClipboard(TextBox sender, TextControlCopyingToClipboardEventArgs args)
    {
        args.Handled = true;
        Copy(sender.SelectedText);
    }

    private async void Copy(string text)
    {
        try
        {
            if (!ClipboardCopy.Copy(text, IsSensitive)) return;

            int currentCopy = ++_copyCount;
            ShowCheck(true);

            await Task.Delay(1500);

            // Si hubo otra copia mientras tanto, ella se encarga de quitar el ✓.
            if (currentCopy == _copyCount) ShowCheck(false);
        }
        catch (Exception)
        {
            // El portapapeles puede estar ocupado: no debe cerrar la app.
        }
    }

    private void ShowCheck(bool copied)
    {
        CopyIcon.Visibility = copied ? Visibility.Collapsed : Visibility.Visible;
        CheckIcon.Visibility = copied ? Visibility.Visible : Visibility.Collapsed;
    }
}
