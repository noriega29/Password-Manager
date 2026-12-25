using System.Security.Cryptography;
using System.Text;

namespace Password_Manager.Security
{
    public static class VaultCrypto
    {
        public const int NonceSize = 12;
        public const int TagSize = 16;

        public static byte[] GenerateDataKey()
        {
            return RandomNumberGenerator.GetBytes(KeyDerivation.KeySize);
        }

        public static byte[] Encrypt(byte[] plaintext, byte[] key)
        {
            byte[] result = new byte[NonceSize + plaintext.Length + TagSize];

            Span<byte> nonce = result.AsSpan(0, NonceSize);
            Span<byte> ciphertext = result.AsSpan(NonceSize, plaintext.Length);
            Span<byte> tag = result.AsSpan(NonceSize + plaintext.Length, TagSize);

            RandomNumberGenerator.Fill(nonce);

            using var aes = new AesGcm(key, TagSize);
            aes.Encrypt(nonce, plaintext, ciphertext, tag);

            return result;
        }

        public static byte[] Decrypt(byte[] payload, byte[] key)
        {
            if (payload.Length < NonceSize + TagSize)
            {
                throw new CryptographicException("The encrypted data is too short.");
            }

            int ciphertextLength = payload.Length - NonceSize - TagSize;

            ReadOnlySpan<byte> nonce = payload.AsSpan(0, NonceSize);
            ReadOnlySpan<byte> ciphertext = payload.AsSpan(NonceSize, ciphertextLength);
            ReadOnlySpan<byte> tag = payload.AsSpan(NonceSize + ciphertextLength, TagSize);

            byte[] plaintext = new byte[ciphertextLength];

            using var aes = new AesGcm(key, TagSize);
            aes.Decrypt(nonce, ciphertext, tag, plaintext);

            return plaintext;
        }

        // Cifra un texto: primero lo convierte a bytes.
        public static byte[] EncryptText(string text, byte[] key)
        {
            byte[] plaintext = Encoding.UTF8.GetBytes(text);

            try
            {
                return Encrypt(plaintext, key);
            }
            finally
            {
                // Borra la copia sin cifrar de la memoria.
                CryptographicOperations.ZeroMemory(plaintext);
            }
        }

        // El camino inverso: descifra y vuelve a formar el texto.
        public static string DecryptText(byte[] payload, byte[] key)
        {
            byte[] plaintext = Decrypt(payload, key);

            try
            {
                return Encoding.UTF8.GetString(plaintext);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(plaintext);
            }
        }
    }
}
