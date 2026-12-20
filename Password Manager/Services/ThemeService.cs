using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Password_Manager.Services;
using Windows.UI.ViewManagement;

public static class ThemeService
{
    // Windows avisa por aquí cuando el usuario cambia su tema (claro u oscuro).
    // Se guarda en un campo estático para que siga vivo mientras la app esté abierta.
    private static readonly UISettings SystemSettings = new();

    private static FrameworkElement? _root;
    private static DispatcherQueue? _dispatcher;
    private static string _themeId = AppThemes.SystemId;

    // Se llama una sola vez, al crear la ventana: recibe el elemento raíz de la ventana
    // y aplica enseguida el tema guardado, antes de que la ventana se vea.
    public static void Initialize(FrameworkElement root, string themeId)
    {
        _root = root;
        _dispatcher = DispatcherQueue.GetForCurrentThread();

        SystemSettings.ColorValuesChanged += SystemSettings_ColorValuesChanged;

        Apply(themeId);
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
    }

    // Windows no dice "estoy en oscuro" directamente: se mira si su color de texto es claro.
    // En un tema oscuro, el texto de Windows es claro (casi blanco).
    private static bool IsSystemDark()
    {
        var foreground = SystemSettings.GetColorValue(UIColorType.Foreground);

        return (5 * foreground.G) + (2 * foreground.R) + foreground.B > 8 * 128;
    }

    // Windows avisa desde un hilo de segundo plano, y solo el hilo de la interfaz
    // puede cambiar la pantalla. Por eso se le pide el cambio.
    // Se vuelve a aplicar el tema guardado: si es "system" cambia con Windows;
    // si es uno elegido (Claro, Oscuro...) queda igual.
    private static void SystemSettings_ColorValuesChanged(UISettings sender, object args)
    {
        _dispatcher?.TryEnqueue(() => Apply(_themeId));
    }
}
