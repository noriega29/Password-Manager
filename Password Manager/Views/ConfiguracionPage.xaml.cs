using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Password_Manager.Views.Settings;

namespace Password_Manager.Views
{
    public sealed partial class ConfiguracionPage : Page
    {
        public ConfiguracionPage()
        {
            InitializeComponent();

            // Seleccionar "Apariencia" por defecto al abrir la app
            SettingsNavView.SelectedItem = SettingsNavView.MenuItems[0];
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
