namespace Password_Manager.Data.Entities;

// Una plataforma de un usuario: agrupa las contraseñas de un mismo sitio.
public class Platform
{
    public int Id { get; set; }

    // Dueño de la plataforma.
    public int UserId { get; set; }

    // Dominio o texto escrito por el usuario, cifrado.
    public byte[] Name { get; set; } = [];

    // Icono del sitio, cifrado. Null mientras no se haya descargado.
    public byte[]? Icon { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
