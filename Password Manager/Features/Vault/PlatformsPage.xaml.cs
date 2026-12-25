using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Password_Manager.Common;

namespace Password_Manager.Features.Vault;

public sealed partial class PlatformsPage : Page
{
    public PlatformsPage()
    {
        InitializeComponent();
    }

    // Se ejecuta cada vez que se entra a la pantalla, también al volver.
    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        try
        {
            List<PlatformSummary> platforms = VaultService.GetPlatforms();

            PlatformList.ItemsSource = platforms;
            EmptyText.Visibility = platforms.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
        catch (Exception)
        {
            NotificationService.Show("No se pudieron cargar tus plataformas.", InfoBarSeverity.Error);
        }
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AddPasswordPage));
    }
}
