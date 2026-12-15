using System.Security.Cryptography;
using Password_Manager.Security;

namespace Password_Manager.Services
{
    // Una cuenta cuyo código de recuperación ya fue comprobado, pero que todavía
    // no tiene contraseña nueva. Guarda la clave de datos abierta, en memoria.
    public sealed class PendingRecovery : IDisposable
    {
        private byte[]? _dataKey;

        internal PendingRecovery(int userId, string username, AccountKeyData keys, byte[] dataKey)
        {
            UserId = userId;
            Username = username;
            Keys = keys;
            _dataKey = dataKey;
        }

        public string Username { get; }

        internal int UserId { get; }

        internal AccountKeyData Keys { get; }

        // Permite usar la clave sin entregarla: el dueño sigue siendo este objeto.
        internal byte[] DataKey => _dataKey ?? throw new InvalidOperationException("La clave de datos ya fue entregada o descartada.");

        // Entrega la clave a quien la va a conservar (la sesión) y deja de ser su dueño.
        internal byte[] TakeDataKey()
        {
            byte[] key = DataKey;
            _dataKey = null;
            return key;
        }

        // Si la recuperación no se completa, la clave se borra de la memoria.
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
