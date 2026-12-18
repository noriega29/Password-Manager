namespace Password_Manager.Services
{
    // Ajustes que se guardan en settings.json y valen aunque no haya una sesión abierta.
    // Cada ajuste nuevo es una propiedad más.
    public sealed class AppSettings
    {
        // Último usuario que inició sesión con "Recordarme" marcado. null = ninguno.
        public string? RememberedUsername { get; set; }

        // true = ningún sonido de la app se reproduce.
        public bool SoundsMuted { get; set; } = false;

        // Volumen de los sonidos de la app, de 0 a 100.
        public int SoundVolume { get; set; } = 40;
    }
}
