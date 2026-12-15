using Windows.ApplicationModel.DataTransfer;

namespace Password_Manager.Services
{
    public static class ClipboardService
    {
        // Copia texto sensible: fuera del historial del portapapeles
        // y sin sincronizarlo con otros equipos.
        // Devuelve true si se pudo copiar.
        public static bool CopySensitiveText(string text)
        {
            var package = new DataPackage();
            package.SetText(text);

            var options = new ClipboardContentOptions
            {
                IsAllowedInHistory = false,
                IsRoamable = false
            };

            if (!Clipboard.SetContentWithOptions(package, options)) return false;

            Clipboard.Flush();
            return true;
        }
    }
}
