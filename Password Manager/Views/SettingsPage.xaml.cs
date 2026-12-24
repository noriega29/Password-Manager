using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Password_Manager.Views.Settings;
using Password_Manager.Features.Generator;
using Password_Manager.Features.Appearance;
using Password_Manager.Features.Auth;

namespace Password_Manager.Views
{
    public sealed partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();

            UpdateSessionUi();

            // Seleccionar "Apariencia" por defecto al abrir la app
            SettingsNavView.SelectedItem = SettingsNavView.MenuItems[0];
        }

        // Cuenta, Drive y Seguridad solo se muestran si hay una sesión abierta.
        private void UpdateSessionUi()
        {
            Visibility visibility = SessionService.IsLoggedIn ? Visibility.Visible : Visibility.Collapsed;

            AccountItem.Visibility = visibility;
            DriveItem.Visibility = visibility;
            SecurityItem.Visibility = visibility;
        }

        private void SettingsNavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            string? tag = args.SelectedItemContainer?.Tag?.ToString();

            Type? page = tag switch
            {
                "AppearancePage" => typeof(AppearancePage),
                "AudioPage" => typeof(AudioPage),
                "AccountPage" => typeof(AccountPage),
                "DrivePage" => typeof(DrivePage),
                "GeneratorSettingsPage" => typeof(GeneratorSettingsPage),
                "SecurityPage" => typeof(SecurityPage),
                _ => null
            };

            if (page is not null)
            {
                SettingsFrame.Navigate(page);
            }
        }
    }
}
