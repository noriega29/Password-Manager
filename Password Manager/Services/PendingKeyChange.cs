using Password_Manager.Security;

namespace Password_Manager.Services
{
    // Un cambio de cerraduras ya preparado, pero que todavía NO está guardado.
    // Vive en memoria mientras el usuario ve su código de recuperación nuevo.
    public sealed class PendingKeyChange : IDisposable
    {
        private PendingRecovery? _recovery;

        // "recovery" solo se envía cuando el cambio viene de recuperar la cuenta:
        // es el dueño de la clave de datos, que se usará para abrir la sesión.
        internal PendingKeyChange(int userId, string username, AccountKeyData keys, string recoveryCode, PendingRecovery? recovery)
        {
            UserId = userId;
            Username = username;
            Keys = keys;
            RecoveryCode = recoveryCode;
            _recovery = recovery;
        }

        public string Username { get; }

        // Se muestra una sola vez al usuario. No se guarda en ningún lado.
        public string RecoveryCode { get; }

        internal int UserId { get; }

        internal AccountKeyData Keys { get; }

        // Comprueba que la clave de datos sigue disponible (cuando el cambio viene de una recuperación).
        // Si alguien la descartó antes de tiempo, falla aquí, antes de guardar nada.
        internal void EnsureReady()
        {
            if (_recovery is not null)
            {
                _ = _recovery.DataKey;
            }
        }

        // Entrega la clave de datos para abrir la sesión.
        // Si el cambio no viene de una recuperación (por ejemplo, desde Cuenta),
        // devuelve null, porque la sesión ya existe.
        internal byte[]? TakeDataKeyForSession()
        {
            if (_recovery is null)
            {
                return null;
            }

            byte[] key = _recovery.TakeDataKey();
            _recovery = null;

            return key;
        }

        // Si el cambio no se confirma, también se borra la clave de la recuperación.
        public void Dispose()
        {
            _recovery?.Dispose();
            _recovery = null;
        }
    }
}