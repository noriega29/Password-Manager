namespace Noriega.UI.Common;

// El color de fondo de cada rol.
public static class RoleColors
{
    public static Rgb Of(Role role) => role switch
    {
        Role.Primary => Rgb.FromHex("#0087FE"),
        Role.Accent => Rgb.FromHex("#7740FF"),
        Role.Success => Rgb.FromHex("#00B15A"),
        Role.Danger => Rgb.FromHex("#E62845"),
        Role.Warning => Rgb.FromHex("#FFC900"),
        Role.Info => Rgb.FromHex("#00B4F8"),
        Role.Inverse => Rgb.FromHex("#F6F7F8"),
        Role.Secondary => Rgb.FromHex("#5D666E"),
        _ => throw new ArgumentOutOfRangeException(nameof(role))
    };
}
