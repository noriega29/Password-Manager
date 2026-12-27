using Windows.ApplicationModel.DataTransfer;

namespace Noriega.UI.Common;

// Copiado al portapapeles que comparten los componentes de la biblioteca.
public static class ClipboardCopy
{
    // Cada app puede asignar aquí su forma de copiar. Devuelve true si se copió.
    public static Func<string, bool>? Handler { get; set; }

    public static bool Copy(string text, bool isSensitive) =>
        Handler?.Invoke(text) ?? CopyByDefault(text, isSensitive);

    private static bool CopyByDefault(string text, bool isSensitive)
    {
        DataPackage package = new DataPackage();
        package.SetText(text);

        if (!isSensitive)
        {
            Clipboard.SetContent(package);
            return true;
        }

        ClipboardContentOptions options = new ClipboardContentOptions
        {
            IsAllowedInHistory = false,
            IsRoamable = false
        };

        return Clipboard.SetContentWithOptions(package, options);
    }
}
