using Microsoft.UI.Xaml.Controls;
using Password_Manager.Services;

namespace Password_Manager.Views.Settings
{
    public sealed partial class AppearancePage : Page
    {
        public AppearancePage()
        {
            InitializeComponent();

            FillThemeList();

            // Primero se elige la opción y recién después se escucha la lista:
            // así poner la opción inicial no cuenta como un cambio del usuario.
            SelectSavedTheme(SettingsService.Load().ThemeId);
            ThemeComboBox.SelectionChanged += ThemeComboBox_SelectionChanged;
        }

        // "Usar configuración del sistema" primero y luego cada tema de la lista.
        // El identificador de cada opción viaja en su Tag.
        private void FillThemeList()
        {
            ThemeComboBox.Items.Add(new ComboBoxItem
            {
                Content = "Usar configuración del sistema",
                Tag = AppThemes.SystemId
            });

            foreach (AppTheme theme in AppThemes.All)
            {
                ThemeComboBox.Items.Add(new ComboBoxItem
                {
                    Content = theme.Name,
                    Tag = theme.Id
                });
            }
        }

        // Si el identificador guardado ya no existe, se muestra "Usar configuración del sistema":
        // es justo lo que ThemeService hace en ese caso.
        private void SelectSavedTheme(string themeId)
        {
            string idToSelect = AppThemes.Find(themeId) is null ? AppThemes.SystemId : themeId;

            ThemeComboBox.SelectedItem = ThemeComboBox.Items
                .OfType<ComboBoxItem>()
                .First(item => (string)item.Tag == idToSelect);
        }

        private void ThemeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ThemeComboBox.SelectedItem is not ComboBoxItem { Tag: string themeId }) return;

            // El cambio se ve al instante.
            ThemeService.Apply(themeId);

            // Se guarda solo el tema, partiendo del archivo tal como está ahora.
            AppSettings current = SettingsService.Load();
            current.ThemeId = themeId;

            // Los ajustes son una comodidad: si no se pueden guardar, la app sigue igual.
            SettingsService.Save(current);
        }
    }
}
