using Password_Manager.Features.Appearance;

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

        // Preferencias del generador de contraseñas: con esto arranca el Generador al abrir la app.
        // Longitud de 6 a 50, igual que el deslizador del Generador.
        public int GeneratorLength { get; set; } = 16;

        public bool GeneratorUppercase { get; set; } = true;

        public bool GeneratorLowercase { get; set; } = true;

        public bool GeneratorNumbers { get; set; } = true;

        public bool GeneratorSymbols { get; set; } = false;

        // Identificador del tema de la app: "system", "light", "dark"...
        // Es texto y no una lista fija: así se pueden agregar temas sin romper los archivos ya guardados.
        public string ThemeId { get; set; } = "system";

        // Color de énfasis: "system" usa el de Windows.
        public string AccentId { get; set; } = AccentColors.SystemId;
    }
}
