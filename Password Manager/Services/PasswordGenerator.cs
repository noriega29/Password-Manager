using System.Security.Cryptography;

namespace Password_Manager.Services
{
    public class PasswordGenerator
    {
        private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        private const string Numbers = "0123456789";
        private const string Symbols = "!@#$%^&*()-_=+[]{};:,.<>?/";

        public string Generate(
            int length,
            bool useUppercase,
            bool useLowercase,
            bool useNumbers,
            bool useSymbols)
        {
            var selectedGroups = new List<string>();

            if (useUppercase) selectedGroups.Add(Uppercase);
            if (useLowercase) selectedGroups.Add(Lowercase);
            if (useNumbers) selectedGroups.Add(Numbers);
            if (useSymbols) selectedGroups.Add(Symbols);

            if (selectedGroups.Count == 0)
                throw new InvalidOperationException("Debe haber al menos un tipo de carácter.");

            if (length < selectedGroups.Count)
                throw new ArgumentException("La longitud es demasiado corta.");

            string pool = string.Concat(selectedGroups);

            var result = new char[length];

            // Un carácter de cada grupo elegido
            for (int i = 0; i < selectedGroups.Count; i++)
            {
                string group = selectedGroups[i];
                result[i] = group[RandomNumberGenerator.GetInt32(group.Length)];
            }

            // Completar con cualquier carácter permitido
            for (int i = selectedGroups.Count; i < length; i++)
            {
                result[i] = pool[RandomNumberGenerator.GetInt32(pool.Length)];
            }

            // Mezclar para que no haya posiciones predecibles
            RandomNumberGenerator.Shuffle(result.AsSpan());

            return new string(result);
        }
    }
}
