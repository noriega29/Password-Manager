using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Noriega.UI.Common;
using Windows.UI;

namespace Noriega.UI.Components.Buttons;

public partial class Button : Microsoft.UI.Xaml.Controls.Button
{
    private static readonly Rgb White = Rgb.FromHex("#FFFFFF");
    private static readonly Rgb DarkText = Rgb.FromHex("#212529");

    private readonly Dictionary<string, SolidColorBrush> _brushes = new();

    public static readonly DependencyProperty VariantProperty =
        DependencyProperty.Register(
            nameof(Variant),
            typeof(Variant),
            typeof(Button),
            new PropertyMetadata(Variant.Solid, OnAppearanceChanged));

    public static readonly DependencyProperty RoleProperty =
        DependencyProperty.Register(
            nameof(Role),
            typeof(Role),
            typeof(Button),
            new PropertyMetadata(Role.Primary, OnAppearanceChanged));

    public Button()
    {
        DefaultStyleKey = typeof(Button); // usa el estilo de Themes/Generic.xaml

        // Un pincel para cada parte del botón en cada estado.
        foreach (string state in new[] { "", "PointerOver", "Pressed", "Disabled" })
        {
            foreach (string part in new[] { "Background", "Foreground", "BorderBrush" })
            {
                string key = "Button" + part + state;
                _brushes[key] = new SolidColorBrush();
                Resources[key] = _brushes[key];
            }
        }

        Loaded += (_, _) => UpdateColors();
        ActualThemeChanged += (_, _) => UpdateColors();
        UpdateColors();
    }

    public Variant Variant
    {
        get => (Variant)GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public Role Role
    {
        get => (Role)GetValue(RoleProperty);
        set => SetValue(RoleProperty, value);
    }

    private static void OnAppearanceChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((Button)sender).UpdateColors();

    private void UpdateColors()
    {
        bool isDark = ActualTheme == ElementTheme.Dark;

        // Inverse contrasta con el fondo: claro en temas oscuros y oscuro en los claros.
        Rgb color = Role == Role.Inverse && !isDark ? DarkText : RoleColors.Of(Role);

        Color solid = ToColor(color, 255);
        Color hover = ToColor(ColorMath.Darken(color, 0.15), 255);
        Color pressed = ToColor(ColorMath.Darken(color, 0.25), 255);
        // Igual que Bootstrap: letra oscura solo en Warning, Info e Inverse (en tema oscuro).
        bool usesDarkText = Role is Role.Warning or Role.Info || (Role == Role.Inverse && isDark);
        Color contrast = ToColor(usesDarkText ? DarkText : White, 255);
        Color roleText = ToColor(ReadableRoleColor(color, isDark), 255);
        Color none = ToColor(color, 0); // transparente

        switch (Variant)
        {
            case Variant.Solid:
                SetState("", solid, contrast, none);
                SetState("PointerOver", hover, contrast, none);
                SetState("Pressed", pressed, contrast, none);
                SetState("Disabled", solid, contrast, none, 166);
                break;

            case Variant.Outline:
                SetState("", none, roleText, solid);
                SetState("PointerOver", solid, contrast, solid);
                SetState("Pressed", pressed, contrast, pressed);
                SetState("Disabled", none, roleText, solid, 166);
                break;

            case Variant.Subtle:
                SetState("", ToColor(color, 45), roleText, none);
                SetState("PointerOver", ToColor(color, 95), roleText, none);
                SetState("Pressed", ToColor(color, 120), roleText, none);
                SetState("Disabled", ToColor(color, 45), roleText, none, 166);
                break;

            case Variant.Text:
                SetState("", none, roleText, none);
                SetState("PointerOver", ToColor(color, 65), roleText, none);
                SetState("Pressed", ToColor(color, 90), roleText, none);
                SetState("Disabled", none, roleText, none, 166);
                break;
        }
    }

    // El color del rol usado como letra: se aclara u oscurece si no se leería sobre el fondo.
    private static Rgb ReadableRoleColor(Rgb color, bool isDark)
    {
        bool isDarkColor = ColorMath.Luminance(color) < 0.4;

        if (isDark)
        {
            return isDarkColor ? ColorMath.Lighten(color, 0.4) : color;
        }

        return isDarkColor ? color : ColorMath.Darken(color, 0.45);
    }

    // Un fondo null significa transparente. 166 de alpha equivale a 65 % de opacidad.
    // opacity 166 equivale al 65 %, para el botón desactivado.
    private void SetState(string state, Color background, Color text, Color border, byte opacity = 255)
    {
        _brushes["ButtonBackground" + state].Color = Fade(background, opacity);
        _brushes["ButtonForeground" + state].Color = Fade(text, opacity);
        _brushes["ButtonBorderBrush" + state].Color = Fade(border, opacity);
    }

    private static Color Fade(Color color, byte opacity)
        => Color.FromArgb((byte)(color.A * opacity / 255), color.R, color.G, color.B);

    private static Color ToColor(Rgb color, byte alpha)
        => Color.FromArgb(alpha, color.R, color.G, color.B);
}
