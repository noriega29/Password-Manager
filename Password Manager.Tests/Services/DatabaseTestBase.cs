using Microsoft.Data.Sqlite;
using Password_Manager.Data;
using Password_Manager.Services;
using Password_Manager.Features.Auth;

namespace Password_Manager.Tests.Services
{
    // Base para las pruebas que usan la base de datos.
    // Cada prueba trabaja con una base nueva en una carpeta temporal,
    // nunca con la real del usuario.
    public abstract class DatabaseTestBase
    {
        private string _directory = string.Empty;

        [TestInitialize]
        public void CreateTemporaryDatabase()
        {
            _directory = Path.Combine(Path.GetTempPath(), "PasswordManagerTests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_directory);

            // Desde aquí, todas las rutas de la app apuntan a la carpeta temporal.
            AppPaths.DataDirectory = _directory;

            // Crea la base con las migraciones reales, igual que al iniciar la app.
            DatabaseInitializer.Initialize();
        }

        [TestCleanup]
        public void DeleteTemporaryDatabase()
        {
            SessionService.End();

            // SQLite reutiliza conexiones abiertas; hay que cerrarlas o Windows no deja borrar el archivo.
            SqliteConnection.ClearAllPools();

            try
            {
                Directory.Delete(_directory, recursive: true);
            }
            catch (IOException)
            {
                // Es una carpeta temporal: si no se pudo borrar ahora, no afecta a las pruebas.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
