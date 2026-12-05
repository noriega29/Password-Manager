using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinUI_Blank_App.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class GeneradorPage : Page
    {
        private bool _isUpperButtonActive = true;
        private bool _isLowerButtonActive = true;
        private bool _isNumberButtonActive = true;
        private bool _isSymbolButtonActive = true;

        public GeneradorPage()
        {
            InitializeComponent();
        }

        private void UpperButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            _isUpperButtonActive = !_isUpperButtonActive;

            UpperImage.Source = new SvgImageSource(
                new Uri(_isUpperButtonActive ? "ms-appx:///Assets/Icons/A-activo.svg" : "ms-appx:///Assets/Icons/A-inactivo.svg"));
        }

        private void LowerButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            _isLowerButtonActive = !_isLowerButtonActive;

            LowerImage.Source = new SvgImageSource(
                new Uri(_isLowerButtonActive ? "ms-appx:///Assets/Icons/a-min-activo.svg" : "ms-appx:///Assets/Icons/a-min-inactivo.svg"));
        }

        private void NumberButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            _isNumberButtonActive = !_isNumberButtonActive;

            NumberImage.Source = new SvgImageSource(
                new Uri(_isNumberButtonActive ? "ms-appx:///Assets/Icons/1-activo.svg" : "ms-appx:///Assets/Icons/1-inactivo.svg"));
        }

        private void SymbolButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            _isSymbolButtonActive = !_isSymbolButtonActive;

            SymbolImage.Source = new SvgImageSource(
                new Uri(_isSymbolButtonActive ? "ms-appx:///Assets/Icons/simbolo-activo.svg" : "ms-appx:///Assets/Icons/simbolo-inactivo.svg"));
        }
    }
}
