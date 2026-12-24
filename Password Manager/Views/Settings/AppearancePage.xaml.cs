using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Noriega.UI.Common;
using Password_Manager.Services;
using Windows.UI.ViewManagement;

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

            FillAccentList();
            UpdateAccentSelection(SettingsService.Load().AccentId);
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

        // Crea un botón redondo por cada color.
        private void FillAccentList()
        {
            foreach (AccentColor accent in AccentColors.All)
            {
                var circle = new Grid();

                // [0] el anillo de "elegido" y [1] el círculo de color.
                circle.Children.Add(new Ellipse
                {
                    Width = 28,
                    Height = 28,
                    StrokeThickness = 2,
                    Stroke = (Brush)Application.Current.Resources["PrimaryTextBrush"]
                });
                circle.Children.Add(new Ellipse { Width = 20, Height = 20, Fill = GetAccentBrush(accent) });

                var button = new Button
                {
                    Width = 32,
                    Height = 32,
                    MinWidth = 0,
                    Padding = new Thickness(0),
                    CornerRadius = new CornerRadius(16),
                    Background = new SolidColorBrush(Colors.Transparent),
                    BorderThickness = new Thickness(0),
                    Content = circle,
                    Tag = accent.Id
                };

                // El nombre aparece al pasar el ratón y lo leen los lectores de pantalla.
                ToolTipService.SetToolTip(button, accent.Name);
                AutomationProperties.SetName(button, accent.Name);
                button.Click += AccentButton_Click;

                AccentPanel.Children.Add(button);
            }
        }

        private static Brush GetAccentBrush(AccentColor accent)
        {
            if (accent.Hex is not null)
            {
                Rgb rgb = Rgb.FromHex(accent.Hex);
                return new SolidColorBrush(ColorHelper.FromArgb(255, rgb.R, rgb.G, rgb.B));
            }

            // "Color de Windows": mitad su color y mitad gris, para distinguirlo.
            Windows.UI.Color windows = new UISettings().GetColorValue(UIColorType.Accent);
            var brush = new LinearGradientBrush
            {
                StartPoint = new Windows.Foundation.Point(0, 0),
                EndPoint = new Windows.Foundation.Point(1, 1)
            };
            brush.GradientStops.Add(new GradientStop { Color = windows, Offset = 0.5 });
            brush.GradientStops.Add(new GradientStop { Color = Colors.Gray, Offset = 0.5 });
            return brush;
        }

        private void AccentButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { Tag: string accentId }) return;

            ThemeService.ApplyAccent(accentId);
            UpdateAccentSelection(accentId);

            AppSettings current = SettingsService.Load();
            current.AccentId = accentId;
            SettingsService.Save(current);
        }

        // Muestra el anillo solo en el color elegido y escribe su nombre.
        private void UpdateAccentSelection(string accentId)
        {
            AccentColor selected = AccentColors.Find(accentId);
            AccentNameText.Text = selected.Name;

            foreach (Button button in AccentPanel.Children.OfType<Button>())
            {
                var ring = (Ellipse)((Grid)button.Content).Children[0];
                ring.Visibility = (string)button.Tag == selected.Id ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}
