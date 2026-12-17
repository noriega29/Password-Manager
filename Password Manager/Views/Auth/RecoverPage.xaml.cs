using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Password_Manager.Services;

namespace Password_Manager.Views.Auth
{
    public sealed partial class RecoverPage : Page
    {
        public RecoverPage()
        {
            InitializeComponent();
        }

        private async void RecoverButton_Click(object sender, RoutedEventArgs e)
        {
            HideError();

            // Se leen aquí, en el hilo de la pantalla: el segundo plano no debe tocar los campos.
            string username = UsernameBox.Text;
            string code = CodeBox.Text;

            SetBusy(true);

            try
            {
                // Comprobar el código es lento a propósito: se hace en segundo plano.
                PendingRecovery? pending = await Task.Run(() => AuthService.BeginRecovery(username, code));

                if (pending is null)
                {
                    // Un solo mensaje, sin decir si falló el usuario o el código.
                    ShowError("El nombre de usuario o el código no son correctos.");
                    return;
                }

                // Desde aquí, la clave abierta es responsabilidad de ResetPasswordPage.
                Frame.Navigate(typeof(ResetPasswordPage), pending);
            }
            catch (Exception)
            {
                NotificationService.Show("No se pudo comprobar el código. Inténtalo de nuevo.", InfoBarSeverity.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void UsernameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            HideError();
        }

        private void CodeBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            HideError();
        }

        private void SetBusy(bool isBusy)
        {
            UsernameBox.IsEnabled = !isBusy;
            CodeBox.IsEnabled = !isBusy;
            RecoverButton.IsEnabled = !isBusy;
            BusyRing.IsActive = isBusy;
            BusyRing.Visibility = isBusy ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ShowError(string message)
        {
            RecoverError.Text = message;
            RecoverError.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            RecoverError.Text = string.Empty;
            RecoverError.Visibility = Visibility.Collapsed;
        }
    }
}
