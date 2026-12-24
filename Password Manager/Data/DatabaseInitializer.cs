using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Password_Manager.Common;
using Password_Manager.Common;

namespace Password_Manager.Data
{
    public static class DatabaseInitializer
    {
        private const int MaxBackups = 5;

        public static void Initialize()
        {
            // Hay que mirarlo ANTES de abrir la base: abrirla crea el archivo
            bool databaseExisted = File.Exists(AppPaths.DatabasePath);

            using var db = new AppDbContext();

            if (!db.Database.GetPendingMigrations().Any()) return;

            if (databaseExisted)
            {
                BackupDatabase(db);
            }

            db.Database.Migrate();
        }

        private static void BackupDatabase(AppDbContext db)
        {
            string backupPath = Path.Combine(
                AppPaths.BackupsDirectory,
                $"vault-{DateTime.Now:yyyyMMdd-HHmmss}.db");

            db.Database.OpenConnection();
            var source = (SqliteConnection)db.Database.GetDbConnection();

            using (var destination = new SqliteConnection(
                new SqliteConnectionStringBuilder
                {
                    DataSource = backupPath,
                    Pooling = false
                }.ToString()))
            {
                destination.Open();
                source.BackupDatabase(destination);
            }

            db.Database.CloseConnection();
            DeleteOldBackups();
        }

        private static void DeleteOldBackups()
        {
            var oldBackups = new DirectoryInfo(AppPaths.BackupsDirectory)
                .GetFiles("vault-*.db")
                .OrderByDescending(file => file.Name)
                .Skip(MaxBackups);

            foreach (var file in oldBackups)
            {
                file.Delete();
            }
        }
    }
}
