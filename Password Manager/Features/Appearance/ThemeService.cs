using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Noriega.UI.Common;
using Windows.UI.ViewManagement;

namespace Password_Manager.Features.Appearance;

public static class ThemeService
{
    // Windows avisa por aquí cuando el usuario cambia su tema (claro u oscuro).
    // Se guarda en un campo estático para que siga vivo mientras la app esté abierta.
    private static readonly UISettings SystemSettings = new();

    private static FrameworkElement? _root;
    private static DispatcherQueue? _dispatcher;
    private static string _themeId = AppThemes.SystemId;
    private static string _accentId = AccentColors.SystemId;

    // Se llama una sola vez, al crear la ventana: recibe el elemento raíz de la ventana
    // y aplica enseguida el tema guardado, antes de que la ventana se vea.
    public static void Initialize(FrameworkElement root, string themeId, string accentId)
    {
        _root = root;
        _dispatcher = DispatcherQueue.GetForCurrentThread();

        SystemSettings.ColorValuesChanged += SystemSettings_ColorValuesChanged;

        Apply(themeId);
        ApplyAccent(accentId);
    }

    // Aplica un tema a toda la app. Si el identificador es "system", está vacío o ya no existe,
    // sigue al de Windows (eso lo decide AppThemes.Resolve).
    public static void Apply(string themeId)
    {
        _themeId = themeId;

        if (_root is null) return;

        AppTheme theme = AppThemes.Resolve(themeId, IsSystemDark());

        // Pone la base clara u oscura en todo lo que hay dentro de la ventana.
        _root.RequestedTheme = theme.Base == ThemeBase.Dark ? ElementTheme.Dark : ElementTheme.Light;

        // Y les pone al tema sus propios colores.
        ApplyColors(theme);
    }

    // Cambia el color de énfasis de los controles nativos.
    public static void ApplyAccent(string accentId)
    {
        _accentId = accentId;

        Rgb[] shades = GetShades(accentId);
        ResourceDictionary resources = Application.Current.Resources;

        // El orden coincide con el de GetShades: base, tres claros y tres oscuros.
        string[] keys =
        [
            "SystemAccentColor",
            "SystemAccentColorLight1", "SystemAccentColorLight2", "SystemAccentColorLight3",
            "SystemAccentColorDark1", "SystemAccentColorDark2", "SystemAccentColorDark3"
        ];

        for (int i = 0; i < keys.Length; i++)
        {
            resources[keys[i]] = ToColor(shades[i]);
        }

        PaintAccentBrushes("Default", shades[2], shades[3]); // Tema oscuro.
        PaintAccentBrushes("Light", shades[4], shades[5]);

        RefreshControls();
    }

    private static Rgb[] GetShades(string accentId)
    {
        string? hex = AccentColors.Find(accentId).Hex;

        // Sin código: se le piden a Windows sus propios tonos.
        if (hex is null)
        {
            return
            [
                SystemShade(UIColorType.Accent),
                SystemShade(UIColorType.AccentLight1), SystemShade(UIColorType.AccentLight2),
                SystemShade(UIColorType.AccentLight3), SystemShade(UIColorType.AccentDark1),
                SystemShade(UIColorType.AccentDark2), SystemShade(UIColorType.AccentDark3)
            ];
        }

        Rgb accent = Rgb.FromHex(hex);

        return
        [
            accent,
            ColorMath.Lighten(accent, 0.15), ColorMath.Lighten(accent, 0.30),
            ColorMath.Lighten(accent, 0.45), ColorMath.Darken(accent, 0.15),
            ColorMath.Darken(accent, 0.30), ColorMath.Darken(accent, 0.45)
        ];
    }

    private static Rgb SystemShade(UIColorType type)
    {
        Windows.UI.Color color = SystemSettings.GetColorValue(type);
        return new Rgb(color.R, color.G, color.B);
    }

    private static void PaintAccentBrushes(string themeKey, Rgb fill, Rgb text)
    {
        foreach (string key in new[] { "AccentFillColorDefaultBrush",
            "AccentFillColorSecondaryBrush", "AccentFillColorTertiaryBrush",
            "TextControlElevationBorderFocusedBrush" })
        {
            PaintBrush(Application.Current.Resources, themeKey, key, ToColor(fill));
        }

        PaintBrush(Application.Current.Resources, themeKey,
            "AccentTextFillColorPrimaryBrush", ToColor(text));
    }

    // Busca el pincel en ese tema, también dentro de los diccionarios combinados.
    private static void PaintBrush(
    ResourceDictionary dictionary, string themeKey, string key, Windows.UI.Color color)
    {
        if (dictionary.ThemeDictionaries.TryGetValue(themeKey, out object? theme)
            && theme is ResourceDictionary colors
            && colors.TryGetValue(key, out object? value))
        {
            if (value is SolidColorBrush solid)
            {
                solid.Color = color;
            }
            else if (value is LinearGradientBrush gradient)
            {
                // El primer punto del degradado es el del color de énfasis.
                gradient.GradientStops[0].Color = color;
            }
        }

        foreach (ResourceDictionary merged in dictionary.MergedDictionaries)
        {
            PaintBrush(merged, themeKey, key, color);
        }
    }

    // Cambiar de base y volver obliga a los controles a leer los colores de nuevo.
    private static void RefreshControls()
    {
        if (_root is null) return;

        ElementTheme current = _root.RequestedTheme;

        _root.RequestedTheme = current == ElementTheme.Dark ? ElementTheme.Light : ElementTheme.Dark;
        _root.RequestedTheme = current;
    }

    private static Windows.UI.Color ToColor(Rgb color)
        => ColorHelper.FromArgb(255, color.R, color.G, color.B);

    // Windows no dice "estoy en oscuro" directamente: se mira si su color de texto es claro.
    // En un tema oscuro, el texto de Windows es claro (casi blanco).
    private static bool IsSystemDark()
    {
        var foreground = SystemSettings.GetColorValue(UIColorType.Foreground);

        return (5 * foreground.G) + (2 * foreground.R) + foreground.B > 8 * 128;
    }

    // Cambia el color de los cuatro pinceles de Colors.xaml. Como todo lo que los usa
    // comparte el mismo pincel, la app entera cambia al instante.
    private static void ApplyColors(AppTheme theme)
    {
        SetBrushColor("PrimaryBackgroundBrush", theme.PrimaryBackground);
        SetBrushColor("SecondaryBackgroundBrush", theme.SecondaryBackground);
        SetBrushColor("TertiaryBackgroundBrush", theme.TertiaryBackground);
        SetBrushColor("PrimaryTextBrush", theme.Text);
    }

    private static void SetBrushColor(string resourceKey, string hex)
    {
        var brush = (SolidColorBrush)Application.Current.Resources[resourceKey];

        // "#RRGGBB": los pares de letras son rojo, verde y azul en hexadecimal.
        byte red = Convert.ToByte(hex.Substring(1, 2), 16);
        byte green = Convert.ToByte(hex.Substring(3, 2), 16);
        byte blue = Convert.ToByte(hex.Substring(5, 2), 16);

        brush.Color = ColorHelper.FromArgb(255, red, green, blue);
    }

    // Windows avisa desde un hilo de segundo plano, y solo el hilo de la interfaz
    // puede cambiar la pantalla. Por eso se le pide el cambio.
    // Se vuelve a aplicar el tema guardado: si es "system" cambia con Windows;
    // si es uno elegido (Claro, Oscuro...) queda igual.
    private static void SystemSettings_ColorValuesChanged(UISettings sender, object args)
    {
        _dispatcher?.TryEnqueue(() =>
        {
            Apply(_themeId);
            ApplyAccent(_accentId);
        });
    }
}
