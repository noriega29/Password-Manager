using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Password_Manager.Common;

namespace Password_Manager.Features.Vault;

public sealed partial class AddPasswordPage : Page
{
    public AddPasswordPage()
    {
        InitializeComponent();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        FormError.Visibility = Visibility.Collapsed;

        if (string.IsNullOrWhiteSpace(UsernameBox.Text) ||
            string.IsNullOrEmpty(PasswordBox.Password) ||
            string.IsNullOrWhiteSpace(SiteBox.Text))
        {
            ShowError("Completa los campos obligatorios.");
            return;
        }

        try
        {
            if (!VaultService.AddEntry(UsernameBox.Text, PasswordBox.Password, SiteBox.Text, NoteBox.Text))
            {
                ShowError("No se pudo guardar. Inténtalo de nuevo.");
                return;
            }
        }
        catch (Exception)
        {
            // Un error sin atrapar en un botón cerraría la app.
            ShowError("No se pudo guardar. Inténtalo de nuevo.");
            return;
        }

        NotificationService.Show("Contraseña guardada.", InfoBarSeverity.Success);
        Frame.GoBack();
    }

    private void ShowError(string message)
    {
        FormError.Text = message;
        FormError.Visibility = Visibility.Visible;
    }
}
