using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Password_Manager.Security;
using Password_Manager.Services;
using Password_Manager.Views.Dialogs;

namespace Password_Manager.Views.Auth
{
    public sealed partial class ResetPasswordPage : Page
    {
        private PendingRecovery? _pending;

        public ResetPasswordPage()
        {
            InitializeComponent();

            // Si el usuario cambia de pestaña, la página no navega: simplemente se descarga.
            Unloaded += (_, _) => DiscardPending();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            _pending = e.Parameter as PendingRecovery;
        }

        // Al salir con la flecha, la página sí navega.
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            DiscardPending();
        }

        private async void ChangeButton_Click(object sender, RoutedEventArgs e)
        {
            HideErrors();

            if (_pending is null)
            {
                // No debería pasar: esta página siempre se abre desde la recuperación.
                if (Frame.CanGoBack)
                {
                    Frame.GoBack();
                }

                return;
            }

            PendingRecovery pending = _pending;
            string newPassword = NewPasswordBox.Password;

            // Esta comprobación es solo de la pantalla: el servicio no conoce la confirmación.
            if (newPassword != ConfirmPasswordBox.Password)
            {
                ShowError(ConfirmPasswordError, "Las contraseñas no coinciden.");

                // Revisión barata para mostrar también el otro problema, en lugar de esconderlo.
                ShowError(NewPasswordError, IssueMessages.For(PasswordPolicy.Check(newPassword)));
                return;
            }

            SetBusy(true);

            try
            {
                // Preparar las dos cerraduras nuevas es lento a propósito: va en segundo plano.
                var (issue, change) = await Task.Run(() => AuthService.PrepareRecovery(pending, newPassword));

                if (change is null)
                {
                    // La contraseña no cumple la política. La recuperación sigue pendiente:
                    // el usuario puede probar con otra sin escribir el código otra vez.
                    ShowError(NewPasswordError, IssueMessages.For(issue));
                    return;
                }

                bool confirmed = await RecoveryCodeDialog.ShowAsync(
                    XamlRoot,
                    change.RecoveryCode,
                    "Este código reemplaza al anterior, que ya no funciona.");

                // Si no confirma, no se guarda nada y la clave sigue en esta página.
                if (!confirmed) return;

                // Guarda las cerraduras nuevas y abre la sesión: CasilleroPage cambia a Plataformas.
                AuthService.ConfirmKeyChange(change);

                NewPasswordBox.Password = string.Empty;
                ConfirmPasswordBox.Password = string.Empty;

                NotificationService.Show("Contraseña cambiada.", InfoBarSeverity.Success);
            }
            catch (Exception)
            {
                NotificationService.Show("No se pudo cambiar la contraseña. Inténtalo de nuevo.", InfoBarSeverity.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void NewPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            HideError(NewPasswordError);

            // El aviso de "no coinciden" depende de los dos campos.
            HideError(ConfirmPasswordError);
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            HideError(ConfirmPasswordError);
        }

        private void SetBusy(bool isBusy)
        {
            NewPasswordBox.IsEnabled = !isBusy;
            ConfirmPasswordBox.IsEnabled = !isBusy;
            ChangeButton.IsEnabled = !isBusy;
            BusyRing.IsActive = isBusy;
            BusyRing.Visibility = isBusy ? Visibility.Visible : Visibility.Collapsed;
        }

        private void HideErrors()
        {
            HideError(NewPasswordError);
            HideError(ConfirmPasswordError);
        }

        private static void HideError(TextBlock target)
        {
            target.Text = string.Empty;
            target.Visibility = Visibility.Collapsed;
        }

        // Si no hay mensaje (null), no muestra nada.
        private static void ShowError(TextBlock target, string? message)
        {
            if (message is null) return;

            target.Text = message;
            target.Visibility = Visibility.Visible;
        }

        // Borra la clave de datos de la memoria. Si ya se entregó a la sesión, no hace nada.
        private void DiscardPending()
        {
            _pending?.Dispose();
            _pending = null;
        }
    }
}
