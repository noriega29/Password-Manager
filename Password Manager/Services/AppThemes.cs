using Password_Manager.Services;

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
        SecondaryBackground: "#EEEEEE",
        TertiaryBackground: "#FFFFFF",
        Text: "#1A1A1A");

    public static readonly AppTheme Dark = new(
        Id: "dark",
        Name: "Oscuro",
        Base: ThemeBase.Dark,
        PrimaryBackground: "#1C1C1C",
        SecondaryBackground: "#202020",
        TertiaryBackground: "#2B2B2B",
        Text: "#FFFFFF");

    // Los temas que el usuario puede elegir, en el orden en que saldrán en la lista.
    // Para agregar uno nuevo: declararlo arriba y sumarlo aquí.
    public static readonly IReadOnlyList<AppTheme> All = new[] { Light, Dark };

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
