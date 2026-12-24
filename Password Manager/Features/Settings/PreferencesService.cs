using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Password_Manager.Common;
using Password_Manager.Data;
using Password_Manager.Data.Entities;
using Password_Manager.Features.Auth;

namespace Password_Manager.Features.Settings;

// Decide de dónde salen los ajustes: sin sesión, de settings.json; con sesión, de la base de datos.
public static class PreferencesService
{
    public static AppSettings Load()
    {
        int? userId = SessionService.CurrentUserId;

        if (userId is null)
        {
            return SettingsService.Load();
        }

        try
        {
            using AppDbContext db = new AppDbContext();

            // Si el usuario todavía no tiene fila, se usa una nueva con los valores por defecto.
            UserSettings row = db.UserSettings.AsNoTracking()
                .FirstOrDefault(s => s.UserId == userId)
                ?? new UserSettings();

            return ToAppSettings(row);
        }
        catch (SqliteException)
        {
            // Igual que con settings.json: los ajustes nunca deben impedir que la app funcione.
            return new AppSettings();
        }
    }

    // Guarda los ajustes donde corresponde. Devuelve false si no se pudo.
    public static bool Save(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        int? userId = SessionService.CurrentUserId;

        if (userId is null)
        {
            return SettingsService.Save(settings);
        }

        try
        {
            using AppDbContext db = new AppDbContext();

            UserSettings? row = db.UserSettings.Find(userId.Value);

            // Primer cambio de este usuario: se crea su fila.
            if (row is null)
            {
                row = new UserSettings { UserId = userId.Value };
                db.UserSettings.Add(row);
            }

            CopyToRow(settings, row);
            db.SaveChanges();

            return true;
        }
        catch (Exception ex) when (ex is DbUpdateException or SqliteException)
        {
            return false;
        }
    }

    // Copia la fila de la base al tipo que ya usan las pantallas.
    private static AppSettings ToAppSettings(UserSettings row)
    {
        return new AppSettings
        {
            SoundsMuted = row.SoundsMuted,
            SoundVolume = row.SoundVolume,
            GeneratorLength = row.GeneratorLength,
            GeneratorUppercase = row.GeneratorUppercase,
            GeneratorLowercase = row.GeneratorLowercase,
            GeneratorNumbers = row.GeneratorNumbers,
            GeneratorSymbols = row.GeneratorSymbols,
            ThemeId = row.ThemeId,
            AccentId = row.AccentId
        };
    }

    // Copia los ajustes a la fila de la base. UserId no se toca.
    private static void CopyToRow(AppSettings settings, UserSettings row)
    {
        row.SoundsMuted = settings.SoundsMuted;
        row.SoundVolume = settings.SoundVolume;
        row.GeneratorLength = settings.GeneratorLength;
        row.GeneratorUppercase = settings.GeneratorUppercase;
        row.GeneratorLowercase = settings.GeneratorLowercase;
        row.GeneratorNumbers = settings.GeneratorNumbers;
        row.GeneratorSymbols = settings.GeneratorSymbols;
        row.ThemeId = settings.ThemeId;
        row.AccentId = settings.AccentId;
    }
}
