using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Password_Manager.Data;
using Password_Manager.Data.Entities;
using Password_Manager.Features.Auth;
using Password_Manager.Security;

namespace Password_Manager.Features.Vault;

// Guarda y consulta las contraseñas del usuario.
public static class VaultService
{
    // Guarda una contraseña del usuario actual. Devuelve false si la base falló.
    public static bool AddEntry(string username, string password, string site, string? note)
    {
        // La pantalla avisará de los campos vacíos; esto es una segunda protección.
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrEmpty(password);
        ArgumentException.ThrowIfNullOrWhiteSpace(site);

        byte[] key = SessionService.GetDataKey(); // Falla si no hay sesión.
        int userId = SessionService.CurrentUserId!.Value;

        try
        {
            using AppDbContext db = new AppDbContext();
            using var transaction = db.Database.BeginTransaction();

            Platform platform = FindOrCreatePlatform(db, userId, PlatformName.FromSite(site), key);
            DateTime now = DateTime.UtcNow;

            db.PasswordEntries.Add(new PasswordEntry
            {
                PlatformId = platform.Id,
                Username = VaultCrypto.EncryptText(username.Trim(), key),
                Password = VaultCrypto.EncryptText(password, key),
                Url = VaultCrypto.EncryptText(site.Trim(), key),
                Note = string.IsNullOrWhiteSpace(note) ? null : VaultCrypto.EncryptText(note, key),
                CreatedAt = now,
                UpdatedAt = now
            });

            db.SaveChanges();
            transaction.Commit();

            return true;
        }
        catch (Exception ex) when (ex is DbUpdateException or SqliteException)
        {
            return false;
        }
    }

    // Devuelve la plataforma del usuario con ese nombre; si no existe, la crea.
    public static Platform FindOrCreatePlatform(AppDbContext db, int userId, string name, byte[] key)
    {
        // La base filtra por usuario; los nombres se comparan ya en memoria, descifrados.
        Platform? platform = db.Platforms
            .Where(p => p.UserId == userId)
            .AsEnumerable()
            .FirstOrDefault(p => string.Equals(
                VaultCrypto.DecryptText(p.Name, key), name, StringComparison.OrdinalIgnoreCase));

        if (platform is not null) return platform;

        DateTime now = DateTime.UtcNow;

        platform = new Platform
        {
            UserId = userId,
            Name = VaultCrypto.EncryptText(name, key),
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Platforms.Add(platform);
        db.SaveChanges(); // Aquí SQLite le asigna su Id.

        return platform;
    }
}
