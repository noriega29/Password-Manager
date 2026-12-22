namespace Password_Manager.Services;

// Un color de tres canales (rojo, verde y azul), cada uno de 0 a 255.
// No depende de WinUI para poder probarlo con pruebas automáticas.
public readonly record struct Rgb(byte R, byte G, byte B)
{
    // Convierte "#RRGGBB" (el # es opcional) en un color.
    public static Rgb FromHex(string hex)
    {
        string digits = hex.TrimStart('#');

        if (digits.Length != 6)
        {
            throw new FormatException($"Color inválido: {hex}");
        }

        return new Rgb(
            Convert.ToByte(digits.Substring(0, 2), 16),
            Convert.ToByte(digits.Substring(2, 2), 16),
            Convert.ToByte(digits.Substring(4, 2), 16));
    }

    // Lo contrario: escribe el color como "#RRGGBB".
    public string ToHex() => $"#{R:X2}{G:X2}{B:X2}";
}
