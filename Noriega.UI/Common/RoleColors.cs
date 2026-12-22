namespace Noriega.UI.Common;

// El color de fondo de cada rol.
public static class RoleColors
{
    public static Rgb Of(Role role) => role switch
    {
        Role.Primary => Rgb.FromHex("#005FB8"),
        Role.Accent => Rgb.FromHex("#6F42C1"),
        Role.Success => Rgb.FromHex("#047857"),
        Role.Danger => Rgb.FromHex("#C42B1C"),
        Role.Warning => Rgb.FromHex("#FFC107"),
        Role.Info => Rgb.FromHex("#0DCAF0"),
        Role.Inverse => Rgb.FromHex("#F8F9FA"),
        Role.Secondary => Rgb.FromHex("#5C636A"),
        _ => throw new ArgumentOutOfRangeException(nameof(role))
    };
}
