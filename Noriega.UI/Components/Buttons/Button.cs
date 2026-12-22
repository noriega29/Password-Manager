using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Noriega.UI.Common;
using Windows.UI;

namespace Noriega.UI.Components.Buttons;

public partial class Button : Microsoft.UI.Xaml.Controls.Button
{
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
        // Las otras variantes las haremos después.
        if (Variant != Variant.Solid)
        {
            return;
        }

        Rgb background = RoleColors.Of(Role);
        Rgb text = ColorMath.ReadableTextOn(background, Rgb.FromHex("#FFFFFF"), Rgb.FromHex("#212529"));

        SetStateColors("", background, text, 255);
        SetStateColors("PointerOver", ColorMath.Darken(background, 0.08), text, 255);
        SetStateColors("Pressed", ColorMath.Darken(background, 0.15), text, 255);
        SetStateColors("Disabled", background, text, 166); // 65 % de opacidad
    }

    // El botón de Windows busca sus colores por estos nombres. Aquí los cambiamos solo para este botón.
    private void SetStateColors(string state, Rgb background, Rgb text, byte alpha)
    {
        Resources["ButtonBackground" + state] = CreateBrush(background, alpha);
        Resources["ButtonBorderBrush" + state] = CreateBrush(background, alpha);
        Resources["ButtonForeground" + state] = CreateBrush(text, alpha);
    }

    private static SolidColorBrush CreateBrush(Rgb color, byte alpha)
        => new(Color.FromArgb(alpha, color.R, color.G, color.B));
}
