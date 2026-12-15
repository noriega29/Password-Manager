using System.Globalization;
using System.Text;

namespace Password_Manager.Security
{
    public static class UsernamePolicy
    {
        public const int MinLength = 3;
        public const int MaxLength = 32;

        // Devuelve el nombre tal como se guardará: sin espacios en los extremos
        // y con las letras con tilde en su forma estándar.
        public static string Clean(string? username)
        {
            return (username ?? string.Empty).Normalize(NormalizationForm.FormC).Trim();
        }

        public static UsernameIssue Check(string? username)
        {
            string cleaned = Clean(username);

            if (cleaned.Length < MinLength)
            {
                return UsernameIssue.TooShort;
            }

            if (cleaned.Length > MaxLength)
            {
                return UsernameIssue.TooLong;
            }

            if (cleaned.Any(IsForbidden))
            {
                return UsernameIssue.InvalidCharacters;
            }

            return UsernameIssue.None;
        }

        // Caracteres de control (tabulador, salto de línea...) y caracteres invisibles
        // de formato (como el espacio de ancho cero). Permitirlos dejaría crear nombres
        // que se ven idénticos a otros o que parecen vacíos.
        private static bool IsForbidden(char character)
        {
            return char.IsControl(character) || char.GetUnicodeCategory(character) == UnicodeCategory.Format;
        }
    }
}
