namespace Password_Manager.Services
{
    public static class AppPaths
    {
        private const string AppFolderName = "Password Manager";
        private const string PortableMarkerFileName = "portable.txt";
        private const string PortableDataFolderName = "UserData";

        // Es portable si existe portable.txt junto al .exe
        public static bool IsPortable { get; } =
            File.Exists(Path.Combine(AppContext.BaseDirectory, PortableMarkerFileName));

        // Carpeta donde se guardan todos los datos del usuario
        public static string DataDirectory { get; internal set; } = IsPortable
            ? Path.Combine(AppContext.BaseDirectory, PortableDataFolderName)
            : Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                AppFolderName);

        public static string DatabasePath => Path.Combine(DataDirectory, "vault.db");
        public static string SettingsPath => Path.Combine(DataDirectory, "settings.json");
        public static string BackupsDirectory => Path.Combine(DataDirectory, "Backups");

        // Crea las carpetas y comprueba que se pueda escribir en ellas.
        // Si no se puede, devuelve false y un mensaje para mostrar al usuario.
        public static bool TryPrepareDataDirectory(out string? errorMessage)
        {
            try
            {
                Directory.CreateDirectory(DataDirectory);
                Directory.CreateDirectory(BackupsDirectory);

                string probe = Path.Combine(DataDirectory, Path.GetRandomFileName());
                File.WriteAllText(probe, string.Empty);
                File.Delete(probe);

                errorMessage = null;
                return true;
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
            {
                errorMessage = $"No se puede escribir en la carpeta de datos:\n{DataDirectory}";
                return false;
            }
        }
    }
}
