using System.Security.Cryptography;
using System.Text;

namespace Password_Manager.Security
{
    public static class KeyDerivation
    {
        public const int SaltSize = 16;
        public const int KeySize = 32;
        public const int DefaultIterations = 3_000_000;

        public static byte[] GenerateSalt()
        {
            return RandomNumberGenerator.GetBytes(SaltSize);
        }

        public static byte[] DeriveKey(string secret, byte[] salt, int iterations)
        {
            ArgumentException.ThrowIfNullOrEmpty(secret);

            string normalized = secret.Normalize(NormalizationForm.FormKC);

            return Rfc2898DeriveBytes.Pbkdf2(
                normalized, salt, iterations, HashAlgorithmName.SHA256, KeySize);
        }
    }
}
