namespace Password_Manager.Features.Appearance;

public static class AppThemes
{
    // No es un tema: significa "seguir el tema de Windows".
    public const string SystemId = "system";

    // Colores provisionales, parecidos a los de Windows. Se reemplazan por los tuyos.
    public static readonly AppTheme Light = new(
        Id: "light",
        Name: "Claro",
        Base: ThemeBase.Light,
        PrimaryBackground: "#F3F3F3",
        SecondaryBackground: "#F3F3F3",
        TertiaryBackground: "#FBFBFB",
        Text: "#1B1B1B");

    public static readonly AppTheme Dark = new(
        Id: "dark",
        Name: "Oscuro",
        Base: ThemeBase.Dark,
        PrimaryBackground: "#0F0F11",
        SecondaryBackground: "#0F0F11",
        TertiaryBackground: "#18191b",
        Text: "#F9FAFA");

    public static readonly AppTheme Midnight = new(
        Id: "midnight",
        Name: "Medianoche",
        Base: ThemeBase.Dark,
        PrimaryBackground: "#0F1924",
        SecondaryBackground: "#171D25",
        TertiaryBackground: "#182535",
        Text: "#F9FAFA");

    // Los temas que el usuario puede elegir, en el orden en que saldrán en la lista.
    // Para agregar uno nuevo: declararlo arriba y sumarlo aquí.
    public static readonly IReadOnlyList<AppTheme> All = new[] { Light, Dark, Midnight };

    public static AppTheme? Find(string? id)
    {
        return All.FirstOrDefault(theme => theme.Id == id);
    }

    // Decide qué tema aplicar. "system", vacío o un identificador que ya no existe
    // siguen a Windows: Oscuro si Windows está en oscuro y Claro si no.
    public static AppTheme Resolve(string? themeId, bool systemIsDark)
    {
        AppTheme? chosen = Find(themeId);

        if (chosen is not null)
        {
            return chosen;
        }

        return systemIsDark ? Dark : Light;
    }
}
