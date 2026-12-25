using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Password_Manager.Features.Vault;

public sealed partial class PlatformsPage : Page
{
    public PlatformsPage()
    {
        InitializeComponent();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AddPasswordPage));
    }
}
