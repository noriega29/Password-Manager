using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Password_Manager.Common;

namespace Password_Manager.Features.Vault;

public sealed partial class EntriesPage : Page
{
    private int _platformId;

    public EntriesPage()
    {
        InitializeComponent();
    }

    // Recibe la plataforma que se pulsó en la lista.
    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is not PlatformSummary platform) return;

        NameText.Text = platform.Name;
        InitialText.Text = platform.Initial;
        IconBrush.Color = PlatformColors.For(platform.Name);

        _platformId = platform.Id;
        LoadEntries();
    }

    private void LoadEntries()
    {
        try
        {
            List<PasswordItem> entries = VaultService.GetEntries(_platformId);
            EntryList.ItemsSource = entries;

            if (entries.Count == 0)
            {
                // Se pide para después, por si la pantalla todavía se está abriendo.
                DispatcherQueue.TryEnqueue(() =>
                {
                    if (Frame?.CanGoBack == true) Frame.GoBack();
                });
            }
        }
        catch (Exception)
        {
            NotificationService.Show("No se pudieron cargar las contraseñas.", InfoBarSeverity.Error);
        }
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AddPasswordPage), (PasswordItem)((Button)sender).Tag);
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        int entryId = (int)((Button)sender).Tag;

        try
        {
            ContentDialog dialog = new ContentDialog
            {
                XamlRoot = XamlRoot,
                RequestedTheme = ActualTheme,
                Title = "Eliminar contraseña",
                Content = "¿Estás seguro de que deseas borrar esta contraseña?",
                PrimaryButtonText = "Sí",
                CloseButtonText = "No",
                DefaultButton = ContentDialogButton.Close
            };

            if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;

            if (!VaultService.DeleteEntry(entryId))
            {
                NotificationService.Show("No se pudo eliminar.", InfoBarSeverity.Error);
                return;
            }

            NotificationService.Show("Contraseña eliminada.", InfoBarSeverity.Success);
            LoadEntries();
        }
        catch (Exception)
        {
            NotificationService.Show("No se pudo eliminar.", InfoBarSeverity.Error);
        }
    }
}
