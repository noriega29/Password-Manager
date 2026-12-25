using Windows.UI;

namespace Password_Manager.Features.Vault;

// Elige el color del círculo de cada plataforma.
public static class PlatformColors
{
    // Colores oscuros para que la inicial blanca se lea bien.
    private static readonly Color[] Palette =
    [
        Color.FromArgb(255, 198, 40, 40),
        Color.FromArgb(255, 173, 20, 87),
        Color.FromArgb(255, 106, 27, 154),
        Color.FromArgb(255, 40, 53, 147),
        Color.FromArgb(255, 21, 101, 192),
        Color.FromArgb(255, 0, 105, 92),
        Color.FromArgb(255, 46, 125, 50),
        Color.FromArgb(255, 191, 54, 12)
    ];

    // El mismo nombre da siempre el mismo color.
    public static Color For(string name) =>
        Palette[name.ToLowerInvariant().Sum(c => (int)c) % Palette.Length];
}
