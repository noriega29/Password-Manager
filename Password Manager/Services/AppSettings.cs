namespace Password_Manager.Services
{
    // Ajustes que se guardan en settings.json y valen aunque no haya una sesión abierta.
    // Cada ajuste nuevo es una propiedad más.
    public sealed class AppSettings
    {
        // Último usuario que inició sesión con "Recordarme" marcado. null = ninguno.
        public string? RememberedUsername { get; set; }
    }
}
