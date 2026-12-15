using System.Security.Cryptography;
using Password_Manager.Security;

namespace Password_Manager.Services
{
    // Una cuenta que ya tiene sus claves, pero que todavía NO está guardada.
    // Vive en memoria mientras el usuario ve su código de recuperación.
    public sealed class PendingRegistration : IDisposable
    {
        private byte[]? _dataKey;

        internal PendingRegistration(string username, AccountKeyData keys, byte[] dataKey, string recoveryCode)
        {
            Username = username;
            Keys = keys;
            RecoveryCode = recoveryCode;
            _dataKey = dataKey;
        }

        public string Username { get; }

        // Se muestra una sola vez al usuario. No se guarda en ningún lado.
        public string RecoveryCode { get; }

        internal AccountKeyData Keys { get; }

        // Entrega la clave de datos a quien la va a usar (la sesión) y deja de ser dueño de ella.
        internal byte[] TakeDataKey()
        {
            byte[] key = _dataKey ?? throw new InvalidOperationException("La clave de datos ya fue entregada o descartada.");
            _dataKey = null;
            return key;
        }

        // Si la cuenta no se llega a guardar, la clave se borra de la memoria.
        public void Dispose()
        {
            if (_dataKey is not null)
            {
                CryptographicOperations.ZeroMemory(_dataKey);
                _dataKey = null;
            }
        }
    }
}
