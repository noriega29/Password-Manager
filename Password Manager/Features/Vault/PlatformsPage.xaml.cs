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
            ListBorder.Visibility = platforms.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        }
        catch (Exception)
        {
            NotificationService.Show("No se pudieron cargar tus plataformas.", InfoBarSeverity.Error);
        }
    }

    // Se ejecuta al preparar cada fila: la última no lleva línea inferior.
    private void PlatformList_ContainerContentChanging(ListViewBase sender, ContainerContentChangingEventArgs args)
    {
        bool isLast = args.ItemIndex == sender.Items.Count - 1;

        args.ItemContainer.BorderThickness = new Thickness(0, 0, 0, isLast ? 0 : 1);
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AddPasswordPage));
    }

    private void PlatformList_ItemClick(object sender, ItemClickEventArgs e)
    {
        Frame.Navigate(typeof(EntriesPage), (PlatformSummary)e.ClickedItem);
    }
}
