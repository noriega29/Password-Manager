using System.Numerics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Noriega.UI.Components.Navigation;
using Password_Manager.Data;
using Password_Manager.Features.Appearance;
using Password_Manager.Features.Generator;
using Password_Manager.Features.Vault;
using Password_Manager.Features.Auth;
using Password_Manager.Features.Settings;
using Password_Manager.Common;

namespace Password_Manager
{
    public sealed partial class MainPage : Page
    {
        private int _notificationCount;

        // Orden de las páginas en la barra, de izquierda a derecha.
        private static readonly Type[] PageOrder =
        [
            typeof(GeneratorPage),
            typeof(VaultPage),
            typeof(SettingsPage)
        ];

        public MainPage()
        {
            InitializeComponent();

            // Las preferencias del generador se cargan antes de seleccionar la primera pestaña:
            // el Generador es la primera que se abre y necesita tenerlas ya listas.
            GeneratorState.Apply(SettingsService.Load());

            // Sombra de la notificación
            NotificationShadow.Receivers.Add(ContentFrame);
            NotificationBar.Translation = new Vector3(0, 0, 32);

            // Seleccionar "Generador" por defecto al abrir la app
            NavView.SelectedItem = NavView.MenuItems[0];

            NotificationService.NotificationRequested += ShowNotification;

            // MainPage vive tanto como la app, así que no hace falta dejar de escuchar.
            SessionService.SessionChanged += OnSessionChanged;
            UpdateSessionUi();

            Loaded += MainPage_Loaded;
        }

        private async void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!AppPaths.TryPrepareDataDirectory(out string? errorMessage))
            {
                await ShowFatalErrorAsync("No se pueden guardar los datos", errorMessage ?? "");
                return;
            }

            SoundService.Apply(SettingsService.Load());

            SoundService.Preload();

            try
            {
                DatabaseInitializer.Initialize();
            }
            catch (Exception ex)
            {
                await ShowFatalErrorAsync(
                    "No se pudo preparar la base de datos",
                    $"{ex.Message}\n\nSi existe una copia de seguridad, está en:\n{AppPaths.BackupsDirectory}");
            }
        }

        private async Task ShowFatalErrorAsync(string title, string message)
        {
            var dialog = new ContentDialog
            {
                XamlRoot = XamlRoot,
                Title = title,
                Content = message,
                CloseButtonText = "Cerrar"
            };

            await dialog.ShowAsync();
            Application.Current.Exit();
        }

        private async void ShowNotification(string message, InfoBarSeverity severity)
        {
            int currentNotification = ++_notificationCount;

            NotificationBar.Message = message;
            NotificationBar.Severity = severity;
            NotificationBar.IsOpen = true;

            if (severity is InfoBarSeverity.Warning or InfoBarSeverity.Error) return;

            await Task.Delay(3000);

            if (currentNotification != _notificationCount) return;

            NotificationBar.IsOpen = false;
        }

        // Aplica los ajustes que correspondan: los del usuario o, sin sesión, los locales.
        private void ApplyPreferences()
        {
            AppSettings settings = PreferencesService.Load();

            ThemeService.Apply(settings.ThemeId);
            ThemeService.ApplyAccent(settings.AccentId);
            SoundService.Apply(settings);
            GeneratorState.Apply(settings);
        }

        // El aviso puede llegar desde un hilo de segundo plano (el inicio de sesión se ejecuta allí),
        // y solo el hilo de la interfaz puede tocar la pantalla.
        private void OnSessionChanged()
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                ApplyPreferences();
                UpdateSessionUi();
            });
        }

        // Muestra "Bienvenido" y la opción de cerrar sesión solo si hay una sesión abierta.
        private void UpdateSessionUi()
        {
            bool isLoggedIn = SessionService.IsLoggedIn;

            if (isLoggedIn)
            {
                WelcomeNameRun.Text = SessionService.CurrentUsername ?? string.Empty;
            }

            Visibility visibility = isLoggedIn ? Visibility.Visible : Visibility.Collapsed;

            WelcomeItem.Visibility = visibility;
            LogoutSeparator.Visibility = visibility;
            LogoutItem.Visibility = visibility;

            // Bóveda muestra el candado abierto mientras haya una sesión.
            string lockIcon = isLoggedIn ? "UnlockIconData" : "LockIconData";
            string lockFillIcon = isLoggedIn ? "UnlockFillIconData" : "LockFillIconData";

            NavigationIcon.SetNormal(VaultNavItem, (string)Application.Current.Resources[lockIcon]);
            NavigationIcon.SetFilled(VaultNavItem, (string)Application.Current.Resources[lockFillIcon]);
        }

        // Navega con una animación que depende de la posición: si la página nueva está más a la
        // izquierda que la actual, entra desde la izquierda; en cualquier otro caso, desde la derecha.
        private void NavigateTo(Type page)
        {
            int previous = Array.IndexOf(PageOrder, ContentFrame.Content?.GetType());
            int next = Array.IndexOf(PageOrder, page);

            // Al abrir la app todavía no hay página (previous es -1): se entra desde la izquierda, como antes.
            bool fromLeft = previous < 0 || next < previous;

            ContentFrame.Navigate(page, null, new SlideNavigationTransitionInfo
            {
                Effect = fromLeft ? SlideNavigationTransitionEffect.FromLeft : SlideNavigationTransitionEffect.FromRight
            });
        }

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItemContainer is NavigationViewItem selectedItem)
            {
                string? tag = selectedItem.Tag?.ToString();

                switch (tag)
                {
                    case "GeneratorPage":
                        NavigateTo(typeof(GeneratorPage));
                        break;

                    case "VaultPage":
                        NavigateTo(typeof(VaultPage));
                        break;
                }
            }
        }

        private void SettingsNavItem_Tapped(object sender, TappedRoutedEventArgs e)
        {
            // Abre el MenuFlyout adjunto al botón de Configuración
            Microsoft.UI.Xaml.Controls.Primitives.FlyoutBase.ShowAttachedFlyout((FrameworkElement)sender);
        }

        private void OpenSettings_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(typeof(SettingsPage));

            // Permitir la selección solo mientras se marca Configuración
            SettingsNavItem.SelectsOnInvoked = true;
            NavView.SelectedItem = SettingsNavItem;
            SettingsNavItem.SelectsOnInvoked = false;
        }

        private void CerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            AuthService.Logout();

            // Siempre se vuelve a Bóveda, que sin sesión muestra el inicio de sesión.
            // Si ya estaba en Bóveda no cambia de pestaña: VaultPage se entera sola.
            NavView.SelectedItem = VaultNavItem;

            NotificationService.Show("Sesión cerrada.", InfoBarSeverity.Success);
        }
    }
}
