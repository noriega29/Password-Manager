using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Password_Manager.Services;

namespace Password_Manager.Views.Auth
{
    public sealed partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();

            // Si hay un usuario recordado, se rellena el campo y el cursor va directo a la contraseña.
            string? rememberedUsername = SettingsService.Load().RememberedUsername;

            if (!string.IsNullOrEmpty(rememberedUsername))
            {
                UsernameBox.Text = rememberedUsername;
                RememberCheckBox.IsChecked = true;

                // El foco solo se puede dar cuando la página ya está en pantalla.
                Loaded += (_, _) => PasswordBox.Focus(FocusState.Programmatic);
            }
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            HideError();

            // Se leen aquí, en el hilo de la pantalla: el segundo plano no debe tocar los campos.
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;

            bool remember = RememberCheckBox.IsChecked == true;

            SetBusy(true);

            try
            {
                // Comprobar la contraseña es lento a propósito: se hace en segundo plano.
                bool success = await Task.Run(() => AuthService.Login(username, password));

                if (!success)
                {
                    // Un solo mensaje, sin decir si falló el usuario o la contraseña.
                    ShowError("Usuario o contraseña incorrectos.");
                    return;
                }

                // La sesión ya está abierta: CasilleroPage lo nota y cambia de página.
                // Se recuerda (o se olvida) el usuario según la casilla.
                SaveRememberedUsername(remember);

                PasswordBox.Password = string.Empty;
            }
            catch (Exception)
            {
                NotificationService.Show("No se pudo iniciar sesión. Inténtalo de nuevo.", InfoBarSeverity.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        // Guarda el nombre tal como está en la cuenta (no como lo escribió el usuario) o lo olvida.
        // Es una comodidad: si no se puede guardar, el inicio de sesión no se interrumpe.
        private static void SaveRememberedUsername(bool remember)
        {
            AppSettings settings = SettingsService.Load();

            settings.RememberedUsername = remember ? SessionService.CurrentUsername : null;

            SettingsService.Save(settings);
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(RegisterPage));
        }

        private void ForgotPasswordButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(RecoverPage));
        }

        private void UsernameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            HideError();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            HideError();
        }

        private void SetBusy(bool isBusy)
        {
            UsernameBox.IsEnabled = !isBusy;
            PasswordBox.IsEnabled = !isBusy;
            LoginButton.IsEnabled = !isBusy;
            RememberCheckBox.IsEnabled = !isBusy;
            ForgotPasswordButton.IsEnabled = !isBusy;
            RegisterButton.IsEnabled = !isBusy;
            BusyRing.IsActive = isBusy;
            BusyRing.Visibility = isBusy ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ShowError(string message)
        {
            LoginError.Text = message;
            LoginError.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            LoginError.Text = string.Empty;
            LoginError.Visibility = Visibility.Collapsed;
        }
    }
}
