using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Noriega.UI.Common;

namespace Noriega.UI.Components.Inputs;

// Muestra un secreto oculto; solo lo pide al pulsar ver o copiar.
public sealed partial class TextBoxSecret : UserControl
{
    private const string Dots = "●●●●●●●●●●";

    private readonly PointerEventHandler _outsideClick;
    private UIElement? _root;
    private bool _revealed;
    private int _copyCount;

    public TextBoxSecret()
    {
        InitializeComponent();
        InnerBox.Text = Dots;

        _outsideClick = Root_PointerPressed;
        LostFocus += OnLostFocus;
        Unloaded += (_, _) => SetRevealed(null);
    }

    // Cada app indica cómo obtener el secreto a partir de su identificador.
    public static Func<object, string?>? SecretProvider { get; set; }

    // Se ejecuta si no se pudo obtener.
    public static Action? Failed { get; set; }

    // Identifica el secreto; el control nunca lo guarda.
    public object? Key { get; set; }

    public string Header
    {
        get => InnerBox.Header as string ?? string.Empty;
        set => InnerBox.Header = value;
    }

    private string? GetSecret()
    {
        try
        {
            string? secret = Key is null ? null : SecretProvider?.Invoke(Key);
            if (secret is null) Failed?.Invoke();
            return secret;
        }
        catch (Exception)
        {
            Failed?.Invoke();
            return null;
        }
    }

    private void RevealButton_Click(object sender, RoutedEventArgs e) =>
        SetRevealed(_revealed ? null : GetSecret());

    // Con un texto lo muestra; con null vuelve a los puntos.
    private void SetRevealed(string? secret)
    {
        _revealed = secret is not null;
        InnerBox.Text = secret ?? Dots;
        EyeIcon.Visibility = _revealed ? Visibility.Collapsed : Visibility.Visible;
        EyeSlashIcon.Visibility = _revealed ? Visibility.Visible : Visibility.Collapsed;

        // Solo se escuchan los clics de la ventana mientras está visible.
        if (_revealed && _root is null && XamlRoot?.Content is UIElement root)
        {
            _root = root;
            _root.AddHandler(PointerPressedEvent, _outsideClick, handledEventsToo: true);
        }
        else if (!_revealed && _root is not null)
        {
            _root.RemoveHandler(PointerPressedEvent, _outsideClick);
            _root = null;
        }
    }

    private void Root_PointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (!IsInside(e.OriginalSource)) SetRevealed(null);
    }

    private void OnLostFocus(object sender, RoutedEventArgs e)
    {
        if (_revealed && XamlRoot is not null && !IsInside(FocusManager.GetFocusedElement(XamlRoot))) SetRevealed(null);
    }

    private bool IsInside(object? element)
    {
        for (var current = element as DependencyObject; current is not null; current = VisualTreeHelper.GetParent(current))
        {
            if (current == this) return true;
        }

        return false;
    }

    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        string? secret = GetSecret();
        if (secret is not null) Copy(secret);
    }

    private void InnerBox_CopyingToClipboard(TextBox sender, TextControlCopyingToClipboardEventArgs args)
    {
        args.Handled = true;
        if (_revealed) Copy(sender.SelectedText);
    }

    private async void Copy(string text)
    {
        try
        {
            if (!ClipboardCopy.Copy(text, isSensitive: true)) return;

            int currentCopy = ++_copyCount;
            ShowCheck(true);
            await Task.Delay(1500);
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
