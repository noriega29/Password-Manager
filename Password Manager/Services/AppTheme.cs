namespace Password_Manager.Services
{
    // Si el tema, por dentro, es claro u oscuro. Los controles propios de Windows
    // (barras de desplazamiento, listas desplegables, diálogos) se dibujan según esto,
    // aunque los colores de la app sean los tuyos.
    public enum ThemeBase
    {
        Light,
        Dark
    }

    // Un tema: su identidad y sus colores. Un "record" es una clase pensada solo para guardar datos.
    // Los colores son texto hexadecimal (#RRGGBB) para que esta clase no dependa de WinUI y se pueda probar.
    public sealed record AppTheme
    (
        string Id,
        string Name,
        ThemeBase Base,
        string PrimaryBackground,
        string SecondaryBackground,
        string TertiaryBackground,
        string Text
    );
}
