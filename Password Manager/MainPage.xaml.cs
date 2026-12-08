using System.Numerics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Password_Manager.Data;
using Password_Manager.Views;
using Password_Manager.Services;

namespace Password_Manager
{
    public sealed partial class MainPage : Page
    {
        private int _notificationCount;

        public MainPage()
        {
            InitializeComponent();

            // Sombra de la notificación
            NotificationShadow.Receivers.Add(ContentFrame);
            NotificationBar.Translation = new Vector3(0, 0, 32);

            // Seleccionar "Generador" por defecto al abrir la app
            NavView.SelectedItem = NavView.MenuItems[0];

            NotificationService.NotificationRequested += ShowNotification;

            Loaded += MainPage_Loaded;
        }

        private async void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!AppPaths.TryPrepareDataDirectory(out string? errorMessage))
            {
                await ShowFatalErrorAsync("No se pueden guardar los datos", errorMessage ?? "");
                return;
            }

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

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItemContainer is NavigationViewItem selectedItem)
            {
                string? tag = selectedItem.Tag?.ToString();

                switch (tag)
                {
                    case "GeneradorPage":
                        ContentFrame.Navigate(typeof(GeneradorPage), null, new SlideNavigationTransitionInfo() { Effect = SlideNavigationTransitionEffect.FromLeft });
                        break;

                    case "CasilleroPage":
                        ContentFrame.Navigate(typeof(CasilleroPage), null, new SlideNavigationTransitionInfo() { Effect = SlideNavigationTransitionEffect.FromRight });
                        break;
                }
            }
        }

        private void SettingsNavItem_Tapped(object sender, TappedRoutedEventArgs e)
        {
            // Abre el MenuFlyout adjunto al botón de Configuración
            Microsoft.UI.Xaml.Controls.Primitives.FlyoutBase.ShowAttachedFlyout((FrameworkElement)sender);
        }

        private void AbrirConfiguracion_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(ConfiguracionPage), null, new SlideNavigationTransitionInfo() { Effect = SlideNavigationTransitionEffect.FromRight });

            // Permitir la selección solo mientras se marca Configuración
            SettingsNavItem.SelectsOnInvoked = true;
            NavView.SelectedItem = SettingsNavItem;
            SettingsNavItem.SelectsOnInvoked = false;
        }

        private void CerrarSesion_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
