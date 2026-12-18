using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Password_Manager.Services;

namespace Password_Manager.Views.Dialogs
{
    public sealed partial class RecoveryCodeDialog : ContentDialog
    {
        private int _copyCount;

        public RecoveryCodeDialog(string recoveryCode, string? notice = null)
        {
            InitializeComponent();

            CodeText.Text = recoveryCode;

            // El aviso es opcional: solo se muestra si alguien lo envía.
            if (notice is not null)
            {
                NoticeText.Text = notice;
                NoticeText.Visibility = Visibility.Visible;
            }
        }

        // Muestra el diálogo y devuelve true solo si el usuario pulsó Continuar.
        public static async Task<bool> ShowAsync(XamlRoot xamlRoot, string recoveryCode, string? notice = null)
        {
            var dialog = new RecoveryCodeDialog(recoveryCode, notice) { XamlRoot = xamlRoot };

            return await dialog.ShowAsync() == ContentDialogResult.Primary;
        }

        // Continuar solo se activa cuando la casilla está marcada.
        private void SavedCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            IsPrimaryButtonEnabled = SavedCheckBox.IsChecked == true;
        }

        // La única salida es Continuar: Esc (cerrar sin pulsar nada) se cancela.
        private void Dialog_Closing(ContentDialog sender, ContentDialogClosingEventArgs args)
        {
            if (args.Result == ContentDialogResult.None)
            {
                args.Cancel = true;
            }
        }

        private async void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ClipboardService.CopySensitiveText(CodeText.Text)) return;

            SoundService.Play(SoundEffect.Copy);

            int currentCopy = ++_copyCount;

            CopyIcon.Visibility = Visibility.Collapsed;
            CheckIcon.Visibility = Visibility.Visible;

            await Task.Delay(1500);

            if (currentCopy != _copyCount) return;

            CheckIcon.Visibility = Visibility.Collapsed;
            CopyIcon.Visibility = Visibility.Visible;
        }
    }
}
