using System.Security.Cryptography;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Password_Manager.Data;
using Password_Manager.Data.Entities;
using Password_Manager.Security;

namespace Password_Manager.Services
{
    public static class AuthService
    {
        // Paso 1 del registro: valida y crea las claves, pero NO guarda nada.
        public static RegistrationResult PrepareRegistration(string? username, string? masterPassword)
        {
            string cleanUsername = UsernamePolicy.Clean(username);

            UsernameIssue usernameIssue = UsernamePolicy.Check(cleanUsername);
            PasswordIssue passwordIssue = PasswordPolicy.Check(masterPassword ?? string.Empty);

            // Solo consultamos la base de datos si el nombre ya es válido.
            if (usernameIssue == UsernameIssue.None && UsernameExists(cleanUsername))
            {
                usernameIssue = UsernameIssue.Taken;
            }

            if (usernameIssue != UsernameIssue.None || passwordIssue != PasswordIssue.None)
            {
                return RegistrationResult.Failed(usernameIssue, passwordIssue);
            }

            // Aquí la contraseña ya pasó la política, así que no es nula ni vacía.
            NewAccountKeys account = AccountCrypto.Create(masterPassword!);

            PendingRegistration pending = new PendingRegistration(
                cleanUsername, account.Keys, account.DataKey, account.RecoveryCode);

            return RegistrationResult.Success(pending);
        }

        // Paso 2 del registro: guarda la cuenta y abre la sesión.
        // Consume el registro pendiente: después de llamarlo ya no se puede reutilizar.
        // Devuelve None si todo salió bien, o Taken si otro proceso se adelantó con ese nombre.
        public static UsernameIssue CompleteRegistration(PendingRegistration pending)
        {
            ArgumentNullException.ThrowIfNull(pending);

            // Se toma primero: si el registro ya se había usado, falla aquí, antes de tocar la base de datos.
            byte[] dataKey = pending.TakeDataKey();
            bool handedToSession = false;

            try
            {
                DateTime now = DateTime.UtcNow;

                User user = new User
                {
                    Username = pending.Username,
                    PasswordKdfIterations = pending.Keys.PasswordKdfIterations,
                    PasswordSalt = pending.Keys.PasswordSalt,
                    PasswordWrappedKey = pending.Keys.PasswordWrappedKey,
                    RecoveryKdfIterations = pending.Keys.RecoveryKdfIterations,
                    RecoverySalt = pending.Keys.RecoverySalt,
                    RecoveryWrappedKey = pending.Keys.RecoveryWrappedKey,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                using (AppDbContext db = new AppDbContext())
                {
                    db.Users.Add(user);

                    try
                    {
                        db.SaveChanges();
                    }
                    catch (DbUpdateException exception) when (IsUniqueViolation(exception))
                    {
                        return UsernameIssue.Taken;
                    }
                }

                // Desde aquí la clave de datos es responsabilidad de la sesión.
                SessionService.Start(user.Id, user.Username, dataKey);
                handedToSession = true;

                return UsernameIssue.None;
            }
            finally
            {
                // Si la clave no llegó a la sesión (nombre ocupado o error), se borra de la memoria.
                if (!handedToSession)
                {
                    CryptographicOperations.ZeroMemory(dataKey);
                }
            }
        }

        // 19 = SQLITE_CONSTRAINT. En la tabla Users la única restricción que puede saltar
        // al insertar es la del nombre único.
        private static bool IsUniqueViolation(DbUpdateException exception)
        {
            return exception.InnerException is SqliteException { SqliteErrorCode: 19 };
        }

        // Inicia sesión. Devuelve true si el usuario existe y la contraseña abre su clave de datos.
        // Al fallar, siempre es el mismo resultado: no se dice si falló el nombre o la contraseña.
        public static bool Login(string? username, string? masterPassword)
        {
            string cleanUsername = UsernamePolicy.Clean(username);

            if (cleanUsername.Length == 0 || string.IsNullOrEmpty(masterPassword))
            {
                return false;
            }

            User? user = FindUser(cleanUsername);

            if (user is null)
            {
                return false;
            }

            if (!AccountCrypto.TryUnlockWithPassword(masterPassword, ToKeyData(user), out byte[]? dataKey))
            {
                return false;
            }

            // La clave de datos pasa a ser responsabilidad de la sesión.
            SessionService.Start(user.Id, user.Username, dataKey);

            UpgradePasswordLockIfOutdated(user, masterPassword, dataKey);

            return true;
        }

        public static void Logout()
        {
            SessionService.End();
        }

        // Paso 1 de la recuperación: comprueba el nombre y el código de recuperación.
        // Devuelve null si no coinciden (sin decir cuál de los dos falló).
        // Quien reciba el objeto debe llamar a Dispose si no llega a completar la recuperación.
        public static PendingRecovery? BeginRecovery(string? username, string? recoveryCode)
        {
            string cleanUsername = UsernamePolicy.Clean(username);

            if (cleanUsername.Length == 0 || string.IsNullOrWhiteSpace(recoveryCode))
            {
                return null;
            }

            User? user = FindUser(cleanUsername);

            if (user is null)
            {
                return null;
            }

            AccountKeyData keys = ToKeyData(user);

            if (!AccountCrypto.TryUnlockWithRecoveryCode(recoveryCode, keys, out byte[]? dataKey))
            {
                return null;
            }

            return new PendingRecovery(user.Id, user.Username, keys, dataKey);
        }

        // Paso 2 de la recuperación: valida la contraseña nueva y prepara las dos cerraduras
        // nuevas y el código nuevo. NO guarda nada ni abre la sesión.
        // Si la contraseña no cumple la política, devuelve el motivo y la recuperación sigue
        // pendiente para que el usuario pruebe con otra.
        public static (PasswordIssue Issue, PendingKeyChange? Change) PrepareRecovery(PendingRecovery pending, string? newPassword)
        {
            ArgumentNullException.ThrowIfNull(pending);

            PasswordIssue issue = PasswordPolicy.Check(newPassword ?? string.Empty);

            if (issue != PasswordIssue.None)
            {
                return (issue, null);
            }

            byte[] dataKey = pending.DataKey;

            // Cerradura nueva para la contraseña y, encima de ella, cerradura nueva para el código.
            AccountKeyData withNewPassword = AccountCrypto.RewrapWithPassword(dataKey, newPassword!, pending.Keys);
            (AccountKeyData finalKeys, string newRecoveryCode) = AccountCrypto.RewrapWithNewRecoveryCode(dataKey, withNewPassword);

            PendingKeyChange change = new PendingKeyChange(
                pending.UserId, pending.Username, finalKeys, newRecoveryCode, pending);

            return (PasswordIssue.None, change);
        }

        // Paso final: el usuario ya vio su código y pulsó Continuar.
        // Guarda las cerraduras nuevas y, si el cambio viene de una recuperación, abre la sesión.
        public static void ConfirmKeyChange(PendingKeyChange change)
        {
            ArgumentNullException.ThrowIfNull(change);

            // Primero se comprueba que todo lo necesario para abrir la sesión sigue disponible,
            // para no guardar nada si luego no se va a poder terminar.
            change.EnsureReady();

            // Si guardar falla, salta una excepción aquí y no se ha cambiado nada:
            // el código viejo sigue valiendo y el cambio sigue pendiente.
            SaveKeys(change.UserId, change.Keys);

            byte[]? dataKey = change.TakeDataKeyForSession();

            if (dataKey is not null)
            {
                SessionService.Start(change.UserId, change.Username, dataKey);
            }
        }

        // Cambia la contraseña maestra del usuario con la sesión abierta.
        // Pide la contraseña actual: se comprueba abriendo de verdad su cerradura.
        // La clave de datos no cambia, así que la sesión sigue abierta.
        public static PasswordChangeResult ChangePassword(string? currentPassword, string? newPassword)
        {
            PasswordIssue newPasswordIssue = PasswordPolicy.Check(newPassword ?? string.Empty);

            User user = FindCurrentUser();
            AccountKeyData keys = ToKeyData(user);

            if (string.IsNullOrEmpty(currentPassword)
                || !AccountCrypto.TryUnlockWithPassword(currentPassword, keys, out byte[]? dataKey))
            {
                return new PasswordChangeResult(false, newPasswordIssue);
            }

            try
            {
                if (newPasswordIssue != PasswordIssue.None)
                {
                    return new PasswordChangeResult(true, newPasswordIssue);
                }

                AccountKeyData newKeys = AccountCrypto.RewrapWithPassword(dataKey, newPassword!, keys);
                SaveKeys(user.Id, newKeys);

                return new PasswordChangeResult(true, PasswordIssue.None);
            }
            finally
            {
                // Esta copia de la clave solo servía para comprobar y volver a cerrar.
                CryptographicOperations.ZeroMemory(dataKey);
            }
        }

        // Paso 1 de "Generar nuevo código": comprueba la contraseña actual y prepara el código nuevo.
        // Devuelve null si la contraseña es incorrecta. NO guarda nada: se confirma con ConfirmKeyChange.
        public static PendingKeyChange? PrepareNewRecoveryCode(string? currentPassword)
        {
            User user = FindCurrentUser();
            AccountKeyData keys = ToKeyData(user);

            if (string.IsNullOrEmpty(currentPassword)
                || !AccountCrypto.TryUnlockWithPassword(currentPassword, keys, out byte[]? dataKey))
            {
                return null;
            }

            try
            {
                (AccountKeyData newKeys, string newRecoveryCode) = AccountCrypto.RewrapWithNewRecoveryCode(dataKey, keys);

                // Sin PendingRecovery: la sesión ya está abierta y no hay clave que entregar.
                return new PendingKeyChange(user.Id, user.Username, newKeys, newRecoveryCode, null);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(dataKey);
            }
        }

        private static User? FindUser(string username)
        {
            using AppDbContext db = new AppDbContext();

            // AsNoTracking: solo vamos a leer, así EF no vigila los cambios del objeto.
            return db.Users.AsNoTracking().FirstOrDefault(user => user.Username == username);
        }

        // Busca en la base de datos al usuario que tiene la sesión abierta.
        // Las pantallas de Cuenta solo existen con sesión, así que no tenerla es un error de programación.
        private static User FindCurrentUser()
        {
            int userId = SessionService.CurrentUserId
                ?? throw new InvalidOperationException("No hay una sesión abierta.");

            using AppDbContext db = new AppDbContext();

            return db.Users.AsNoTracking().FirstOrDefault(user => user.Id == userId)
                ?? throw new InvalidOperationException("La cuenta ya no existe.");
        }

        // Junta las seis columnas de cifrado de un User en el objeto que entiende AccountCrypto.
        private static AccountKeyData ToKeyData(User user)
        {
            return new AccountKeyData(
                user.PasswordKdfIterations, user.PasswordSalt, user.PasswordWrappedKey,
                user.RecoveryKdfIterations, user.RecoverySalt, user.RecoveryWrappedKey);
        }

        // Si la cerradura de la contraseña usa menos repeticiones que las actuales,
        // la rehace con las actuales. Solo toca la cerradura de la contraseña.
        private static void UpgradePasswordLockIfOutdated(User user, string masterPassword, byte[] dataKey)
        {
            if (user.PasswordKdfIterations >= KeyDerivation.DefaultIterations)
            {
                return;
            }

            AccountKeyData upgraded = AccountCrypto.RewrapWithPassword(dataKey, masterPassword, ToKeyData(user));

            try
            {
                SaveKeys(user.Id, upgraded);
            }
            catch (DbUpdateException)
            {
                // Es una mejora opcional: si no se pudo guardar, no se bloquea el inicio de sesión.
                // Se volverá a intentar en el próximo.
            }
        }

        // Guarda en la base de datos las dos cerraduras de un usuario.
        // Es una sola operación: o se guarda todo o no se guarda nada.
        private static void SaveKeys(int userId, AccountKeyData keys)
        {
            using AppDbContext db = new AppDbContext();

            User user = db.Users.Find(userId)
                ?? throw new InvalidOperationException("La cuenta ya no existe.");

            user.PasswordKdfIterations = keys.PasswordKdfIterations;
            user.PasswordSalt = keys.PasswordSalt;
            user.PasswordWrappedKey = keys.PasswordWrappedKey;
            user.RecoveryKdfIterations = keys.RecoveryKdfIterations;
            user.RecoverySalt = keys.RecoverySalt;
            user.RecoveryWrappedKey = keys.RecoveryWrappedKey;
            user.UpdatedAt = DateTime.UtcNow;

            db.SaveChanges();
        }

        private static bool UsernameExists(string username)
        {
            using AppDbContext db = new AppDbContext();

            return db.Users.Any(user => user.Username == username);
        }
    }
}
