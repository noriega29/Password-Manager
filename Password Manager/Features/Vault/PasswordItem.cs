namespace Password_Manager.Features.Vault;

// Lo que muestra cada tarjeta. La contraseña no se incluye a propósito.
public sealed class PasswordItem(int id, string username, string url, string? note)
{
    public int Id { get; } = id;
    public string Username { get; } = username;
    public string Url { get; } = url;
    public string? Note { get; } = note;

    public bool CanOpen => PlatformName.ToWebAddress(Url) is not null;
}
