using System.Security.Cryptography;

namespace Password_Manager.Services
{
    public static class SessionService
    {
        private static byte[]? _dataKey;

        public static int? CurrentUserId { get; private set; }
        public static string? CurrentUsername { get; private set; }

        public static bool IsLoggedIn => _dataKey is not null;

        public static event Action? SessionChanged;

        // SessionService se queda con este arreglo y lo borrará al terminar la sesión
        public static void Start(int userId, string username, byte[] dataKey)
        {
            Clear();

            CurrentUserId = userId;
            CurrentUsername = username;
            _dataKey = dataKey;

            SessionChanged?.Invoke();
        }

        public static void End()
        {
            if (!IsLoggedIn) return;

            Clear();
            SessionChanged?.Invoke();
        }

        public static byte[] GetDataKey()
        {
            return _dataKey ?? throw new InvalidOperationException("There is no active session.");
        }

        private static void Clear()
        {
            if (_dataKey is not null)
            {
                CryptographicOperations.ZeroMemory(_dataKey);
            }

            _dataKey = null;
            CurrentUserId = null;
            CurrentUsername = null;
        }
    }
}
