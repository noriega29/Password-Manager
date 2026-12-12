namespace Password_Manager.Security
{
    public static class PasswordPolicy
    {
        public const int MinLength = 12;

        private static readonly HashSet<string> CommonPasswords =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "123456789012", "1234567890123", "123123123123", "1q2w3e4r5t6y",
                "qwertyuiopas", "qwertyuiop12", "qwerty123456", "asdfghjkl123",
                "abcdefghijkl", "password1234", "password12345", "passwordpassword",
                "passw0rd1234", "mypassword123", "administrator", "changeme1234",
                "letmein12345", "welcome12345", "iloveyou1234", "contraseña1234",
                "contraseña12345", "bienvenido123"
            };

        public static PasswordIssue Check(string password)
        {
            if (password.Length < MinLength)
            {
                return PasswordIssue.TooShort;
            }

            if (password.Distinct().Count() == 1)
            {
                return PasswordIssue.SingleRepeatedCharacter;
            }

            if (CommonPasswords.Contains(password))
            {
                return PasswordIssue.TooCommon;
            }

            return PasswordIssue.None;
        }
    }
}
