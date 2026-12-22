namespace Password_Manager.Services;

// Cuentas con colores: mezclar, aclarar, oscurecer y medir contraste.
public static class ColorMath
{
    private static readonly Rgb White = new(255, 255, 255);
    private static readonly Rgb Black = new(0, 0, 0);

    // Por debajo de esta luminosidad un color se considera "oscuro".
    private const double DarkColorLimit = 0.4;

    // Mezcla dos colores. amount 0 = solo 'from'; 1 = solo 'to'; 0.5 = mitad y mitad.
    public static Rgb Mix(Rgb from, Rgb to, double amount)
    {
        amount = Math.Clamp(amount, 0, 1);

        return new Rgb(
            MixChannel(from.R, to.R, amount),
            MixChannel(from.G, to.G, amount),
            MixChannel(from.B, to.B, amount));
    }

    private static byte MixChannel(byte from, byte to, double amount)
        => (byte)Math.Round(from + (to - from) * amount);

    public static Rgb Lighten(Rgb color, double amount) => Mix(color, White, amount);

    public static Rgb Darken(Rgb color, double amount) => Mix(color, Black, amount);

    // Aclara los colores oscuros y oscurece los claros. Sirve para los estados
    // "al pasar el mouse" y "al presionar": siempre se nota el cambio.
    public static Rgb Shift(Rgb color, double amount)
        => Luminance(color) < DarkColorLimit ? Lighten(color, amount) : Darken(color, amount);

    // Qué tan claro percibe el ojo un color: 0 = negro, 1 = blanco (fórmula WCAG).
    public static double Luminance(Rgb color)
    {
        static double Linear(byte channel)
        {
            double value = channel / 255.0;
            return value <= 0.03928 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * Linear(color.R) + 0.7152 * Linear(color.G) + 0.0722 * Linear(color.B);
    }

    // Contraste entre dos colores: de 1 (iguales) a 21 (negro sobre blanco).
    // Para letra normal, el mínimo recomendado es 4,5.
    public static double Contrast(Rgb first, Rgb second)
    {
        double a = Luminance(first);
        double b = Luminance(second);

        return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
    }

    // De las dos letras posibles, devuelve la que más se lee sobre ese fondo.
    public static Rgb ReadableTextOn(Rgb background, Rgb lightText, Rgb darkText)
        => Contrast(background, lightText) >= Contrast(background, darkText) ? lightText : darkText;
}
