using System.Numerics;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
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

                    case "ConfiguracionPage":
                        break;
                }
            }
        }

        private void SettingsNavItem_Tapped(object sender, Microsoft.UI.Xaml.Input.TappedRoutedEventArgs e)
        {
            // Abre el MenuFlyout adjunto al botón de Configuración
            Microsoft.UI.Xaml.Controls.Primitives.FlyoutBase.ShowAttachedFlyout((Microsoft.UI.Xaml.FrameworkElement)sender);
        }

        private void AbrirConfiguracion_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(ConfiguracionPage), null, new DrillInNavigationTransitionInfo());
        }

        private void CerrarSesion_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {

        }
    }
}
