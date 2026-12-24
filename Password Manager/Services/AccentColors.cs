namespace Password_Manager.Services
{
    // Hex es null en "Color de Windows", porque ese color lo da el sistema.
    public sealed record AccentColor(string Id, string Name, string? Hex);

    public static class AccentColors
    {
        public const string SystemId = "system";

        public static readonly IReadOnlyList<AccentColor> All = (AccentColor[])
        [
            new(SystemId, "Color de Windows", null),
            new("orange", "Naranja", "#F7913D"),
            new("blue", "Azul", "#1E84E4"),
            new("indigo", "Índigo", "#7277E0"),
            new("purple", "Morado", "#A566DC"),
            new("pink", "Rosa", "#E33F96"),
            new("red", "Rojo", "#E64B4B"),
            new("amber", "Ámbar", "#C17D0F"),
            new("green", "Verde", "#3A9540")
        ];

        // Si el identificador ya no existe, se usa el color de Windows.
        public static AccentColor Find(string? id)
            => All.FirstOrDefault(color => color.Id == id) ?? All[0];
    }
}
