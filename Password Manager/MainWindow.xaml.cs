using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Password_Manager.Services;
using Windows.Graphics;
using WinRT.Interop;

namespace Password_Manager;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // El tema se aplica antes de que la ventana se muestre, para que no haya parpadeo.
        ThemeService.Initialize((FrameworkElement)Content, SettingsService.Load().ThemeId);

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

        // Navigate the root frame to the main page on startup.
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
