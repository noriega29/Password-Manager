using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using Password_Manager.Services;

namespace Password_Manager.Views
{
    public sealed partial class GeneradorPage : Page
    {
        private bool _isUpperButtonActive = true;
        private bool _isLowerButtonActive = true;
        private bool _isNumberButtonActive = true;
        private bool _isSymbolButtonActive = false;

        private readonly PasswordGenerator _generator = new();

        public GeneradorPage()
        {
            InitializeComponent();

            GeneratePassword();
        }

        private void GeneratePassword()
        {
            PasswordText.Text = _generator.Generate(
                (int)LengthSlider.Value,
                _isUpperButtonActive,
                _isLowerButtonActive,
                _isNumberButtonActive,
                _isSymbolButtonActive);
        }

        private bool CanToggle(bool isActive)
        {
            int activeCount = 0;

            if (_isUpperButtonActive) activeCount++;
            if (_isLowerButtonActive) activeCount++;
            if (_isNumberButtonActive) activeCount++;
            if (_isSymbolButtonActive) activeCount++;

            return !isActive || activeCount > 1;
        }

        private void RegenerateButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            GeneratePassword();
        }

        private void LengthSlider_ValueChanged(object sender, Microsoft.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            if (PasswordText is null) return;

            GeneratePassword();
        }

        private void UpperButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (!CanToggle(_isUpperButtonActive)) return;

            _isUpperButtonActive = !_isUpperButtonActive;

            UpperImage.Source = new SvgImageSource(
                new Uri(_isUpperButtonActive ? "ms-appx:///Assets/Icons/A-activo.svg" : "ms-appx:///Assets/Icons/A-inactivo.svg"));

            GeneratePassword();
        }

        private void LowerButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (!CanToggle(_isLowerButtonActive)) return;
            
            _isLowerButtonActive = !_isLowerButtonActive;

            LowerImage.Source = new SvgImageSource(
                new Uri(_isLowerButtonActive ? "ms-appx:///Assets/Icons/a-min-activo.svg" : "ms-appx:///Assets/Icons/a-min-inactivo.svg"));

            GeneratePassword();
        }

        private void NumberButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (!CanToggle(_isNumberButtonActive)) return;
            
            _isNumberButtonActive = !_isNumberButtonActive;

            NumberImage.Source = new SvgImageSource(
                new Uri(_isNumberButtonActive ? "ms-appx:///Assets/Icons/1-activo.svg" : "ms-appx:///Assets/Icons/1-inactivo.svg"));

            GeneratePassword();
        }

        private void SymbolButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (!CanToggle(_isSymbolButtonActive)) return;
            
            _isSymbolButtonActive = !_isSymbolButtonActive;

            SymbolImage.Source = new SvgImageSource(
                new Uri(_isSymbolButtonActive ? "ms-appx:///Assets/Icons/simbolo-activo.svg" : "ms-appx:///Assets/Icons/simbolo-inactivo.svg"));

            GeneratePassword();
        }
    }
}
