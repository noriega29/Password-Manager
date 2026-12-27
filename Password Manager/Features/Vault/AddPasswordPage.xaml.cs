using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Noriega.UI.Common;
using Password_Manager.Common;

namespace Password_Manager.Features.Vault;

public sealed partial class AddPasswordPage : Page
{
    // Null al agregar; con valor, el Id de la contraseña que se edita.
    private int? _editingId;

    public AddPasswordPage()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is not PasswordItem item) return;

        _editingId = item.Id;
        TitleText.Text = "Editar contraseña";
        AddButton.Content = "Actualizar";
        AddButton.Role = Role.Primary;

        UsernameBox.Text = item.Username;
        SiteBox.Text = item.Url;
        NoteBox.Text = item.Note ?? string.Empty;

        try
        {
            PasswordBox.Password = VaultService.GetPassword(item.Id) ?? string.Empty;
        }
        catch (Exception)
        {
            ShowError("No se pudo cargar la contraseña.");
        }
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
            bool saved = _editingId is int id
                ? VaultService.UpdateEntry(id, UsernameBox.Text, PasswordBox.Password, SiteBox.Text, NoteBox.Text)
                : VaultService.AddEntry(UsernameBox.Text, PasswordBox.Password, SiteBox.Text, NoteBox.Text);

            if (!saved)
            {
                ShowError("No se pudo guardar. Inténtalo de nuevo.");
                return;
            }
        }
        catch (Exception)
        {
            ShowError("No se pudo guardar. Inténtalo de nuevo.");
            return;
        }

        string message = _editingId is null ? "Contraseña guardada." : "Contraseña actualizada.";
        NotificationService.Show(message, InfoBarSeverity.Success);
        Frame.GoBack();
    }

    private void ShowError(string message)
    {
        FormError.Text = message;
        FormError.Visibility = Visibility.Visible;
    }
}
