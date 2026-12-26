using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Password_Manager.Common;

namespace Password_Manager.Features.Vault;

public sealed partial class EntriesPage : Page
{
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

        try
        {
            EntryList.ItemsSource = VaultService.GetEntries(platform.Id);
        }
        catch (Exception)
        {
            NotificationService.Show("No se pudieron cargar las contraseñas.", InfoBarSeverity.Error);
        }
    }
}
