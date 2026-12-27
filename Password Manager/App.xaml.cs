using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Noriega.UI.Common;
using Noriega.UI.Components.Inputs;
using Password_Manager.Common;
using Password_Manager.Features.Vault;

namespace Password_Manager
{
    public partial class App : Application
    {
        private Window? _window;

        public App()
        {
            InitializeComponent();

            // Todos los TextBoxCopy copian con las reglas de esta app.
            ClipboardCopy.Handler = text =>
            {
                if (!ClipboardService.CopySensitiveText(text))
                {
                    NotificationService.Show("No se pudo copiar.", InfoBarSeverity.Error);
                    return false;
                }

                SoundService.Play(SoundEffect.Copy);
                return true;
            };

            // La regla también reconoce "youtube.com" sin "https://".
            TextBoxOpen.AddressResolver = PlatformName.ToWebAddress;
            TextBoxOpen.OpenFailed = () =>
                NotificationService.Show("No se pudo abrir la dirección.", InfoBarSeverity.Error);

            TextBoxSecret.SecretProvider = key => VaultService.GetPassword((int)key);
            TextBoxSecret.Failed = () =>
                NotificationService.Show("No se pudo obtener la contraseña.", InfoBarSeverity.Error);
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            _window.Activate();
        }
    }
}
