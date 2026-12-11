using System.Security.Cryptography;

namespace Password_Manager.Security
{
    public static class RecoveryCode
    {
        // 32 símbolos (5 bits cada uno), sin 0, O, 1 ni I para evitar confusiones
        private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        private const int GroupCount = 5;
        private const int GroupSize = 4;
        private const int CodeLength = GroupCount * GroupSize;

        public static string Generate()
        {
            char[] chars = new char[CodeLength];

            for (int i = 0; i < CodeLength; i++)
            {
                chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
            }

            return Format(new string(chars));
        }

        // Quita espacios y guiones y pasa a mayúsculas
        public static string Normalize(string code)
        {
            return new string(code
                .Where(c => !char.IsWhiteSpace(c) && c != '-')
                .Select(char.ToUpperInvariant)
                .ToArray());
        }

        public static bool IsValid(string code)
        {
            string normalized = Normalize(code);

            return normalized.Length == CodeLength
                && normalized.All(c => Alphabet.Contains(c));
        }

        private static string Format(string code)
        {
            return string.Join("-", Enumerable
                .Range(0, GroupCount)
                .Select(i => code.Substring(i * GroupSize, GroupSize)));
        }
    }
}
