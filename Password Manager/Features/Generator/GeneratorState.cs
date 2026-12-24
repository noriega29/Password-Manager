using Password_Manager.Common;

namespace Password_Manager.Features.Generator;

// Lo que el Generador está usando ahora mismo, guardado en memoria mientras la app está abierta.
// Nada de esto se escribe en disco: al cerrar la app se pierde y el Generador vuelve a
// arrancar con las preferencias guardadas en Configuración.
public static class GeneratorState
{
    // Mismo rango que el deslizador del Generador.
    public const int MinLength = 6;
    public const int MaxLength = 50;

    public static int Length { get; set; } = DefaultSettings.GeneratorLength;

    public static bool Uppercase { get; set; } = DefaultSettings.GeneratorUppercase;

    public static bool Lowercase { get; set; } = DefaultSettings.GeneratorLowercase;

    public static bool Numbers { get; set; } = DefaultSettings.GeneratorNumbers;

    public static bool Symbols { get; set; } = DefaultSettings.GeneratorSymbols;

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
            Uppercase = DefaultSettings.GeneratorUppercase;
            Lowercase = DefaultSettings.GeneratorLowercase;
            Numbers = DefaultSettings.GeneratorNumbers;
            Symbols = DefaultSettings.GeneratorSymbols;
        }
    }
}
