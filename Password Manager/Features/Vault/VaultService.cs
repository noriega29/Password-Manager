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

    // Actualiza una contraseña del usuario actual; si cambia el sitio, la mueve de plataforma.
    public static bool UpdateEntry(int entryId, string username, string password, string site, string? note)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrEmpty(password);
        ArgumentException.ThrowIfNullOrWhiteSpace(site);

        byte[] key = SessionService.GetDataKey();
        int userId = SessionService.CurrentUserId!.Value;

        try
        {
            using AppDbContext db = new AppDbContext();
            using var transaction = db.Database.BeginTransaction();

            PasswordEntry? entry = db.PasswordEntries.SingleOrDefault(e => e.Id == entryId
                && db.Platforms.Any(p => p.Id == e.PlatformId && p.UserId == userId));

            if (entry is null) return false;

            int oldPlatformId = entry.PlatformId;
            Platform platform = FindOrCreatePlatform(db, userId, PlatformName.FromSite(site), key);

            entry.PlatformId = platform.Id;
            entry.Username = VaultCrypto.EncryptText(username.Trim(), key);
            entry.Password = VaultCrypto.EncryptText(password, key);
            entry.Url = VaultCrypto.EncryptText(site.Trim(), key);
            entry.Note = string.IsNullOrWhiteSpace(note) ? null : VaultCrypto.EncryptText(note, key);
            entry.UpdatedAt = DateTime.UtcNow;
            db.SaveChanges();

            // Si se mudó y la plataforma anterior quedó vacía, se borra.
            if (!db.PasswordEntries.Any(e => e.PlatformId == oldPlatformId))
            {
                db.Platforms.Where(p => p.Id == oldPlatformId).ExecuteDelete();
            }

            transaction.Commit();
            return true;
        }
        catch (Exception ex) when (ex is DbUpdateException or SqliteException)
        {
            return false;
        }
    }

    // Descifra una sola contraseña, solo cuando se pide. Null si no es del usuario actual.
    public static string? GetPassword(int entryId)
    {
        byte[] key = SessionService.GetDataKey();
        int userId = SessionService.CurrentUserId!.Value;

        using AppDbContext db = new AppDbContext();

        byte[]? encrypted = db.PasswordEntries
            .Where(e => e.Id == entryId
                && db.Platforms.Any(p => p.Id == e.PlatformId && p.UserId == userId))
            .Select(e => e.Password)
            .SingleOrDefault();

        return encrypted is null ? null : VaultCrypto.DecryptText(encrypted, key);
    }

    // Borra una contraseña del usuario actual, y su plataforma si queda vacía.
    public static bool DeleteEntry(int entryId)
    {
        int userId = SessionService.CurrentUserId!.Value;

        try
        {
            using AppDbContext db = new AppDbContext();
            using var transaction = db.Database.BeginTransaction();

            PasswordEntry? entry = db.PasswordEntries.SingleOrDefault(e => e.Id == entryId
                && db.Platforms.Any(p => p.Id == e.PlatformId && p.UserId == userId));

            if (entry is null) return false;

            db.PasswordEntries.Remove(entry);
            db.SaveChanges();

            if (!db.PasswordEntries.Any(e => e.PlatformId == entry.PlatformId))
            {
                db.Platforms.Where(p => p.Id == entry.PlatformId).ExecuteDelete();
            }

            transaction.Commit();
            return true;
        }
        catch (Exception ex) when (ex is DbUpdateException or SqliteException)
        {
            return false;
        }
    }

    // Plataformas del usuario actual, en orden alfabético.
    public static List<PlatformSummary> GetPlatforms()
    {
        byte[] key = SessionService.GetDataKey();
        int userId = SessionService.CurrentUserId!.Value;

        using AppDbContext db = new AppDbContext();

        return db.Platforms
            .Where(p => p.UserId == userId)
            .Select(p => new { p.Id, p.Name, Count = db.PasswordEntries.Count(e => e.PlatformId == p.Id) })
            .AsEnumerable()
            .Select(p => new PlatformSummary(p.Id, VaultCrypto.DecryptText(p.Name, key), p.Count))
            .OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    // Contraseñas de una plataforma del usuario actual, de la más antigua a la más nueva.
    public static List<PasswordItem> GetEntries(int platformId)
    {
        byte[] key = SessionService.GetDataKey();
        int userId = SessionService.CurrentUserId!.Value;

        using AppDbContext db = new AppDbContext();

        return db.PasswordEntries
            .Where(e => e.PlatformId == platformId
                && db.Platforms.Any(p => p.Id == platformId && p.UserId == userId))
            .OrderBy(e => e.Id)
            .Select(e => new { e.Id, e.Username, e.Url, e.Note })
            .AsEnumerable()
            .Select(e => new PasswordItem(
                e.Id,
                VaultCrypto.DecryptText(e.Username, key),
                VaultCrypto.DecryptText(e.Url, key),
                e.Note is null ? null : VaultCrypto.DecryptText(e.Note, key)))
            .ToList();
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
