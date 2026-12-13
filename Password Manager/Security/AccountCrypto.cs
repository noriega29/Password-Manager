using System.Security.Cryptography;
using System.Diagnostics.CodeAnalysis;

namespace Password_Manager.Security
{
    public static class AccountCrypto
    {
        // Crea las claves de una cuenta nueva.
        public static NewAccountKeys Create(string masterPassword)
        {
            ArgumentException.ThrowIfNullOrEmpty(masterPassword);

            byte[] dataKey = VaultCrypto.GenerateDataKey();
            string recoveryCode = RecoveryCode.Generate();
            int iterations = KeyDerivation.DefaultIterations;

            // Dos cerraduras para la misma clave de datos.
            // El código se normaliza igual que cuando el usuario lo escriba después.
            (byte[] Salt, byte[] WrappedKey) passwordLock = WrapDataKey(dataKey, masterPassword, iterations);
            (byte[] Salt, byte[] WrappedKey) recoveryLock = WrapDataKey(dataKey, RecoveryCode.Normalize(recoveryCode), iterations);

            AccountKeyData keys = new AccountKeyData(
                iterations, passwordLock.Salt, passwordLock.WrappedKey,
                iterations, recoveryLock.Salt, recoveryLock.WrappedKey);

            return new NewAccountKeys(keys, dataKey, recoveryCode);
        }

        // Abre la clave de datos con la contraseña maestra.
        // Devuelve false si la contraseña es incorrecta (o si los datos están dañados).
        public static bool TryUnlockWithPassword(string masterPassword, AccountKeyData keys, [NotNullWhen(true)] out byte[]? dataKey)
        {
            ArgumentNullException.ThrowIfNull(keys);

            return TryUnwrapDataKey(masterPassword, keys.PasswordSalt, keys.PasswordKdfIterations, keys.PasswordWrappedKey, out dataKey);
        }

        // Abre la clave de datos con el código de recuperación.
        // Acepta minúsculas y con o sin guiones.
        public static bool TryUnlockWithRecoveryCode(string recoveryCode, AccountKeyData keys, [NotNullWhen(true)] out byte[]? dataKey)
        {
            ArgumentNullException.ThrowIfNull(keys);

            dataKey = null;

            if (string.IsNullOrWhiteSpace(recoveryCode))
            {
                return false;
            }

            string normalizedCode = RecoveryCode.Normalize(recoveryCode);

            // Si el código ni siquiera tiene la forma correcta, no vale la pena
            // gastar tiempo derivando una clave.
            if (!RecoveryCode.IsValid(normalizedCode))
            {
                return false;
            }

            return TryUnwrapDataKey(normalizedCode, keys.RecoverySalt, keys.RecoveryKdfIterations, keys.RecoveryWrappedKey, out dataKey);
        }

        // Cambia la contraseña maestra: vuelve a cerrar la clave de datos con la nueva.
        // La cerradura del código de recuperación no se toca.
        public static AccountKeyData RewrapWithPassword(byte[] dataKey, string newMasterPassword, AccountKeyData currentKeys)
        {
            ArgumentNullException.ThrowIfNull(dataKey);
            ArgumentNullException.ThrowIfNull(currentKeys);
            ArgumentException.ThrowIfNullOrEmpty(newMasterPassword);

            int iterations = KeyDerivation.DefaultIterations;
            (byte[] Salt, byte[] WrappedKey) passwordLock = WrapDataKey(dataKey, newMasterPassword, iterations);

            return currentKeys with
            {
                PasswordKdfIterations = iterations,
                PasswordSalt = passwordLock.Salt,
                PasswordWrappedKey = passwordLock.WrappedKey
            };
        }

        // Genera un código de recuperación nuevo: vuelve a cerrar la clave de datos con él.
        // La cerradura de la contraseña no se toca. El código viejo deja de servir.
        public static (AccountKeyData Keys, string RecoveryCode) RewrapWithNewRecoveryCode(byte[] dataKey, AccountKeyData currentKeys)
        {
            ArgumentNullException.ThrowIfNull(dataKey);
            ArgumentNullException.ThrowIfNull(currentKeys);

            string recoveryCode = RecoveryCode.Generate();
            int iterations = KeyDerivation.DefaultIterations;
            (byte[] Salt, byte[] WrappedKey) recoveryLock = WrapDataKey(dataKey, RecoveryCode.Normalize(recoveryCode), iterations);

            AccountKeyData keys = currentKeys with
            {
                RecoveryKdfIterations = iterations,
                RecoverySalt = recoveryLock.Salt,
                RecoveryWrappedKey = recoveryLock.WrappedKey
            };

            return (keys, recoveryCode);
        }

        // Intenta abrir una cerradura. Es el espejo de WrapDataKey.
        private static bool TryUnwrapDataKey(string secret, byte[] salt, int iterations, byte[] wrappedKey, [NotNullWhen(true)] out byte[]? dataKey)
        {
            dataKey = null;

            if (string.IsNullOrEmpty(secret))
            {
                return false;
            }

            byte[] wrappingKey = KeyDerivation.DeriveKey(secret, salt, iterations);

            try
            {
                dataKey = VaultCrypto.Decrypt(wrappedKey, wrappingKey);
                return true;
            }
            catch (CryptographicException)
            {
                // Clave equivocada: el tag de AES-GCM no coincide.
                return false;
            }
            finally
            {
                CryptographicOperations.ZeroMemory(wrappingKey);
            }
        }

        // Cierra la clave de datos con una clave derivada de "secret" (contraseña o código).
        private static (byte[] Salt, byte[] WrappedKey) WrapDataKey(byte[] dataKey, string secret, int iterations)
        {
            byte[] salt = KeyDerivation.GenerateSalt();
            byte[] wrappingKey = KeyDerivation.DeriveKey(secret, salt, iterations);

            try
            {
                byte[] wrappedKey = VaultCrypto.Encrypt(dataKey, wrappingKey);
                return (salt, wrappedKey);
            }
            finally
            {
                // La clave derivada solo sirve para este cierre: se borra de la memoria.
                CryptographicOperations.ZeroMemory(wrappingKey);
            }
        }
    }
}
