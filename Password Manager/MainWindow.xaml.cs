using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Password_Manager.Features.Appearance;
using Windows.Graphics;
using WinRT.Interop;
using Password_Manager.Common;

namespace Password_Manager;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // El nombre de la app sale de AppInfo
        Title = AppInfo.Name;
        AppNameText.Text = AppInfo.Name;

        AppSettings settings = SettingsService.Load();
        ThemeService.Initialize((FrameworkElement)Content, settings.ThemeId, settings.AccentId);

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        // Oculta los botones de Windows dándoles una altura de cero.
        AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Collapsed;

        AppWindow.SetIcon("Assets/AppIcon.ico");

        // 1. Obtener el identificador interno de la ventana de Windows
        var hWnd = WindowNative.GetWindowHandle(this);
        var windowId = Win32Interop.GetWindowIdFromWindow(hWnd);
        var appWindow = AppWindow.GetFromWindowId(windowId);

        // 2. Establecer el tamaño exacto de 960x600
        appWindow.Resize(new SizeInt32(960, 600));

        // 3. Bloquear el cambio de tamaño y el botón de maximizar
        if (appWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsResizable = false;
            presenter.IsMaximizable = false;
        }

        // Cuando cambie la navegación, se muestra u oculta la flecha.
        BackNavigationService.Changed += UpdateBackButton;

        // Al iniciar, el marco principal muestra la página principal.
        RootFrame.Navigate(typeof(MainPage));
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        // El "presenter" controla cómo se muestra la ventana.
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.Minimize();
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void UpdateBackButton()
    {
        BackButton.Visibility = BackNavigationService.CanGoBack
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        BackNavigationService.GoBack();
    }
}
