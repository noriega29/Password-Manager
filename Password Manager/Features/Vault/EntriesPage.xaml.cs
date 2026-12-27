using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Password_Manager.Common;

namespace Password_Manager.Features.Vault;

public sealed partial class EntriesPage : Page
{
    private const string Dots = "●●●●●●●●●●";
    // La fila que tiene la contraseña visible, si hay alguna.
    private Grid? _revealedRow;
    private int _platformId;

    public EntriesPage()
    {
        InitializeComponent();

        // Escucha los clics de toda la ventana mientras esta pantalla está abierta.
        PointerEventHandler outsideClick = Root_PointerPressed;
        UIElement? root = null;

        Loaded += (_, _) =>
        {
            root = XamlRoot.Content;
            root.AddHandler(PointerPressedEvent, outsideClick, handledEventsToo: true);
        };
        Unloaded += (_, _) => root?.RemoveHandler(PointerPressedEvent, outsideClick);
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

    private void CopyUsername_Click(object sender, RoutedEventArgs e)
    {
        Button button = (Button)sender;
        Copy(button, () => (string)button.Tag);
    }

    private void CopyPassword_Click(object sender, RoutedEventArgs e)
    {
        Button button = (Button)sender;
        Copy(button, () => VaultService.GetPassword((int)button.Tag));
    }

    // Copia el texto, suena y muestra ✓ un momento.
    private async void Copy(Button button, Func<string?> getText)
    {
        try
        {
            string? text = getText();

            if (text is null || !ClipboardService.CopySensitiveText(text))
            {
                NotificationService.Show("No se pudo copiar.", InfoBarSeverity.Error);
                return;
            }

            SoundService.Play(SoundEffect.Copy);

            UIElementCollection icons = ((Grid)button.Content).Children;
            icons[0].Visibility = Visibility.Collapsed;
            icons[1].Visibility = Visibility.Visible;

            await Task.Delay(1500);

            icons[0].Visibility = Visibility.Visible;
            icons[1].Visibility = Visibility.Collapsed;
        }
        catch (Exception)
        {
            NotificationService.Show("No se pudo copiar.", InfoBarSeverity.Error);
        }
    }

    private void RevealPassword_Click(object sender, RoutedEventArgs e)
    {
        Button button = (Button)sender;
        Grid row = (Grid)button.Parent;
        bool wasRevealed = row == _revealedRow;

        HideRevealed();
        if (wasRevealed) return;

        try
        {
            string? password = VaultService.GetPassword((int)button.Tag);
            if (password is null) return;

            SetRow(row, password, revealed: true);
            _revealedRow = row;
        }
        catch (Exception)
        {
            NotificationService.Show("No se pudo mostrar la contraseña.", InfoBarSeverity.Error);
        }
    }

    private void HideRevealed()
    {
        if (_revealedRow is null) return;

        SetRow(_revealedRow, Dots, revealed: false);
        _revealedRow = null;
    }

    // Cambia el texto del campo y el icono del ojo.
    private static void SetRow(Grid row, string text, bool revealed)
    {
        ((TextBox)row.Children[0]).Text = text;

        UIElementCollection icons = ((Grid)((Button)row.Children[1]).Content).Children;
        icons[0].Visibility = revealed ? Visibility.Collapsed : Visibility.Visible;
        icons[1].Visibility = revealed ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Root_PointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (!IsInRevealedRow(e.OriginalSource)) HideRevealed();
    }

    private void PasswordRow_LostFocus(object sender, RoutedEventArgs e)
    {
        if (sender == _revealedRow && !IsInRevealedRow(FocusManager.GetFocusedElement(XamlRoot)))
        {
            HideRevealed();
        }
    }

    private bool IsInRevealedRow(object? element)
    {
        for (var current = element as DependencyObject; current is not null; current = VisualTreeHelper.GetParent(current))
        {
            if (current == _revealedRow) return true;
        }

        return false;
    }

    // Si se copia a mano (Ctrl+C), también queda fuera del historial del portapapeles.
    private void Password_CopyingToClipboard(TextBox sender, TextControlCopyingToClipboardEventArgs args)
    {
        args.Handled = true;
        ClipboardService.CopySensitiveText(sender.SelectedText);
    }

    private async void OpenSite_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Uri? address = PlatformName.ToWebAddress((string)((Button)sender).Tag);

            if (address is null || !await Windows.System.Launcher.LaunchUriAsync(address))
            {
                NotificationService.Show("No se pudo abrir la dirección.", InfoBarSeverity.Error);
            }
        }
        catch (Exception)
        {
            NotificationService.Show("No se pudo abrir la dirección.", InfoBarSeverity.Error);
        }
    }

    private void LoadEntries()
    {
        _revealedRow = null;

        try
        {
            List<PasswordItem> entries = VaultService.GetEntries(_platformId);
            EntryList.ItemsSource = entries;

            // Sin contraseñas, la plataforma ya no existe: se vuelve a la lista.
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

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        int entryId = (int)((Button)sender).Tag;

        try
        {
            HideRevealed();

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

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AddPasswordPage), (PasswordItem)((Button)sender).Tag);
    }
}
