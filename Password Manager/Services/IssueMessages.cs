using Password_Manager.Security;

namespace Password_Manager.Services
{
    // Textos que se muestran al usuario para cada motivo de rechazo.
    // Devuelve null cuando no hay ningún problema que mostrar.
    public static class IssueMessages
    {
        public static string? For(UsernameIssue issue) => issue switch
        {
            UsernameIssue.TooShort => $"El nombre de usuario debe tener al menos {UsernamePolicy.MinLength} caracteres.",
            UsernameIssue.TooLong => $"El nombre de usuario no puede tener más de {UsernamePolicy.MaxLength} caracteres.",
            UsernameIssue.InvalidCharacters => "El nombre de usuario tiene caracteres no permitidos (como saltos de línea o caracteres invisibles).",
            UsernameIssue.Taken => "Ese nombre de usuario ya está en uso.",
            _ => null
        };

        public static string? For(PasswordIssue issue) => issue switch
        {
            PasswordIssue.TooShort => $"La contraseña debe tener al menos {PasswordPolicy.MinLength} caracteres.",
            PasswordIssue.SingleRepeatedCharacter => "La contraseña no puede ser un solo carácter repetido.",
            PasswordIssue.TooCommon => "Esa contraseña es demasiado común. Elige otra.",
            _ => null
        };
    }
}
