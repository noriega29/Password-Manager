namespace Password_Manager.Data.Entities;

// Una contraseña guardada dentro de una plataforma.
public class PasswordEntry
{
    public int Id { get; set; }

    // Plataforma a la que pertenece.
    public int PlatformId { get; set; }

    // Datos del usuario, cada uno cifrado por separado.
    public byte[] Username { get; set; } = [];
    public byte[] Password { get; set; } = [];
    public byte[] Url { get; set; } = [];

    // La nota es opcional: null si no escribió nada.
    public byte[]? Note { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
