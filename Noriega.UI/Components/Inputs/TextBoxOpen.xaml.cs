using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.System;

namespace Noriega.UI.Components.Inputs;

// Texto de solo lectura con un botón para abrirlo en el navegador.
public sealed partial class TextBoxOpen : UserControl
{
    public TextBoxOpen()
    {
        InitializeComponent();
    }

    // Convierte el texto en una dirección; null si no se puede abrir. Cada app puede reemplazarlo.
    public static Func<string, Uri?> AddressResolver { get; set; } = ResolveByDefault;

    // Se ejecuta si no se pudo abrir.
    public static Action? OpenFailed { get; set; }

    public string Header
    {
        get => InnerBox.Header as string ?? string.Empty;
        set => InnerBox.Header = value;
    }

    public string Text
    {
        get => InnerBox.Text;
        set
        {
            InnerBox.Text = value;
            OpenButton.IsEnabled = AddressResolver(value) is not null;
        }
    }

    private async void OpenButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Uri? address = AddressResolver(Text);

            if (address is null || !await Launcher.LaunchUriAsync(address))
            {
                OpenFailed?.Invoke();
            }
        }
        catch (Exception)
        {
            OpenFailed?.Invoke();
        }
    }

    // Solo direcciones web completas.
    private static Uri? ResolveByDefault(string text) =>
        Uri.TryCreate(text, UriKind.Absolute, out Uri? uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? uri
            : null;
}
