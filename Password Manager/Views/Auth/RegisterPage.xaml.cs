using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Password_Manager.Security;
using Password_Manager.Services;
using Password_Manager.Views.Dialogs;

namespace Password_Manager.Views.Auth
{
    public sealed partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private async void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            ClearErrors();

            string username = UsernameBox.Text;
            string password = PasswordBox.Password;

            // Esta comprobación es solo de la pantalla: el servicio no conoce la confirmación.
            if (password != ConfirmPasswordBox.Password)
            {
                ShowError(ConfirmPasswordError, "Las contraseñas no coinciden.");

                // Revisión barata (sin cifrado ni base de datos) para mostrar
                // también los otros problemas, en lugar de esconderlos.
                ShowError(UsernameError, IssueMessages.For(UsernamePolicy.Check(username)));
                ShowError(PasswordError, IssueMessages.For(PasswordPolicy.Check(password)));
                return;
            }

            SetBusy(true);

            try
            {
                // Derivar las claves es lento a propósito: se hace en segundo plano
                // para que la ventana no se quede congelada.
                RegistrationResult result = await Task.Run(() => AuthService.PrepareRegistration(username, password));

                if (!result.Succeeded)
                {
                    ShowError(UsernameError, IssueMessages.For(result.UsernameIssue));
                    ShowError(PasswordError, IssueMessages.For(result.PasswordIssue));
                    return;
                }

                await FinishRegistrationAsync(result.Pending!);
            }
            catch (Exception)
            {
                // Esto es un método "async void": una excepción sin atrapar cerraría la app.
                NotificationService.Show("No se pudo crear la cuenta. Inténtalo de nuevo.", InfoBarSeverity.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        // Se vuelve a Login con GoBack en lugar de navegar hacia delante:
        // así el historial no crece cada vez que el usuario va y viene entre las dos.
        private void GoToLoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }

        // Muestra el código y, solo si el usuario confirma, guarda la cuenta.
        private async Task FinishRegistrationAsync(PendingRegistration pending)
        {
            // "using" garantiza el Dispose: si el usuario no confirma o algo falla,
            // la clave de datos se borra de la memoria. Si todo sale bien, la sesión
            // ya se quedó con la clave y el Dispose no hace nada.
            using (pending)
            {
                bool confirmed = await RecoveryCodeDialog.ShowAsync(XamlRoot, pending.RecoveryCode);

                if (!confirmed) return;

                UsernameIssue issue = AuthService.CompleteRegistration(pending);

                if (issue != UsernameIssue.None)
                {
                    // Otra persona se adelantó con ese nombre entre el paso 1 y el 2.
                    ShowError(UsernameError, IssueMessages.For(issue));
                    return;
                }
            }

            NotificationService.Show("Cuenta creada.", InfoBarSeverity.Success);
            ClearForm();
        }

        private void SetBusy(bool isBusy)
        {
            UsernameBox.IsEnabled = !isBusy;
            PasswordBox.IsEnabled = !isBusy;
            ConfirmPasswordBox.IsEnabled = !isBusy;
            CreateButton.IsEnabled = !isBusy;
            BusyRing.IsActive = isBusy;
            BusyRing.Visibility = isBusy ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ClearErrors()
        {
            HideError(UsernameError);
            HideError(PasswordError);
            HideError(ConfirmPasswordError);
        }

        private static void HideError(TextBlock target)
        {
            target.Text = string.Empty;
            target.Visibility = Visibility.Collapsed;
        }

        private void UsernameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            HideError(UsernameError);
        }

        // Cambiar la contraseña también quita el aviso de "no coinciden",
        // porque ese aviso depende de los dos campos.
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            HideError(PasswordError);
            HideError(ConfirmPasswordError);
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            HideError(ConfirmPasswordError);
        }

        // Si no hay mensaje (null), no muestra nada.
        private static void ShowError(TextBlock target, string? message)
        {
            if (message is null) return;

            target.Text = message;
            target.Visibility = Visibility.Visible;
        }

        private void ClearForm()
        {
            UsernameBox.Text = string.Empty;
            PasswordBox.Password = string.Empty;
            ConfirmPasswordBox.Password = string.Empty;
        }
    }
}
