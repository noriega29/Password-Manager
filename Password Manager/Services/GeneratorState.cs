namespace Password_Manager.Services
{
    // Lo que el Generador está usando ahora mismo, guardado en memoria mientras la app está abierta.
    // Nada de esto se escribe en disco: al cerrar la app se pierde y el Generador vuelve a
    // arrancar con las preferencias guardadas en Configuración.
    public static class GeneratorState
    {
        // Mismo rango que el deslizador del Generador.
        public const int MinLength = 6;
        public const int MaxLength = 50;

        public static int Length { get; set; } = 16;

        public static bool Uppercase { get; set; } = true;

        public static bool Lowercase { get; set; } = true;

        public static bool Numbers { get; set; } = true;

        public static bool Symbols { get; set; } = false;

        // Copia las preferencias de los ajustes al estado actual.
        // Se llama al iniciar la app y cada vez que el usuario cambia algo en Configuración.
        public static void Apply(AppSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            // Un settings.json editado a mano podría traer valores imposibles.
            Length = Math.Clamp(settings.GeneratorLength, MinLength, MaxLength);

            bool anyType = settings.GeneratorUppercase
                || settings.GeneratorLowercase
                || settings.GeneratorNumbers
                || settings.GeneratorSymbols;

            if (anyType)
            {
                Uppercase = settings.GeneratorUppercase;
                Lowercase = settings.GeneratorLowercase;
                Numbers = settings.GeneratorNumbers;
                Symbols = settings.GeneratorSymbols;
            }
            else
            {
                // Sin ningún tipo activo no se puede generar nada: se vuelve a los de siempre.
                Uppercase = true;
                Lowercase = true;
                Numbers = true;
                Symbols = false;
            }
        }
    }
}
