using System.Text.Json;

namespace Password_Manager.Services
{
    public static class SettingsService
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        // Lee settings.json. Si no existe o está dañado, devuelve los valores por defecto:
        // los ajustes son una comodidad y nunca deben impedir que la app funcione.
        public static AppSettings Load()
        {
            try
            {
                if (!File.Exists(AppPaths.SettingsPath))
                {
                    return new AppSettings();
                }

                string json = File.ReadAllText(AppPaths.SettingsPath);

                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                return new AppSettings();
            }
        }

        // Guarda settings.json. Devuelve false si no se pudo; quien llama decide si le importa.
        public static bool Save(AppSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            try
            {
                Directory.CreateDirectory(AppPaths.DataDirectory);

                // Se escribe primero en un archivo temporal y luego se reemplaza el original:
                // si algo falla a mitad de la escritura, settings.json no queda a medias.
                string tempPath = AppPaths.SettingsPath + ".tmp";

                File.WriteAllText(tempPath, JsonSerializer.Serialize(settings, JsonOptions));
                File.Move(tempPath, AppPaths.SettingsPath, overwrite: true);

                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
