using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Password_Manager.Services;
using Windows.ApplicationModel.DataTransfer;

namespace Password_Manager.Views
{
    public sealed partial class GeneradorPage : Page
    {
        private bool _isUpperButtonActive = true;
        private bool _isLowerButtonActive = true;
        private bool _isNumberButtonActive = true;
        private bool _isSymbolButtonActive = false;

        private readonly PasswordGenerator _generator = new();
        private int _copyCount;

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

            UpdateStrength();
        }

        private void UpdateStrength()
        {
            int poolSize = _generator.GetPoolSize(
                _isUpperButtonActive,
                _isLowerButtonActive,
                _isNumberButtonActive,
                _isSymbolButtonActive);

            double bits = PasswordStrength.CalculateBits((int)LengthSlider.Value, poolSize);

            var (text, color) = PasswordStrength.GetLevel(bits) switch
            {
                StrengthLevel.VeryWeak => ("Muy débil", ColorHelper.FromArgb(255, 239, 68, 68)),
                StrengthLevel.Weak => ("Débil", ColorHelper.FromArgb(255, 249, 115, 22)),
                StrengthLevel.Secure => ("Segura", ColorHelper.FromArgb(255, 234, 179, 8)),
                _ => ("Muy segura", ColorHelper.FromArgb(255, 16, 185, 129))
            };

            SecurityLabel.Text = text;
            SecurityProgressBar.Value = Math.Min(bits, 100);
            SecurityProgressBar.Foreground = new SolidColorBrush(color);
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

        private void RegenerateButton_Click(object sender, RoutedEventArgs e)
        {
            GeneratePassword();
        }

        private async void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            await CopyPassword();
        }

        private async void PasswordText_Tapped(object sender, TappedRoutedEventArgs e)
        {
            await CopyPassword();
        }

        private async Task CopyPassword()
        {
            var package = new DataPackage();
            package.SetText(PasswordText.Text);

            var options = new ClipboardContentOptions
            {
                IsAllowedInHistory = false,
                IsRoamable = false
            };

            if (Clipboard.SetContentWithOptions(package, options))
            {
                Clipboard.Flush();
                await ShowCopiedFeedback();
            }
        }

        private async Task ShowCopiedFeedback()
        {
            int currentCopy = ++_copyCount;

            CopyIcon.Visibility = Visibility.Collapsed;
            CheckIcon.Visibility = Visibility.Visible;

            await Task.Delay(1500);

            if (currentCopy != _copyCount) return;

            CheckIcon.Visibility = Visibility.Collapsed;
            CopyIcon.Visibility = Visibility.Visible;
        }

        private void LengthSlider_ValueChanged(object sender, RangeBaseValueChangedEventArgs e)
        {
            if (PasswordText is null) return;

            GeneratePassword();
        }

        private void UpperButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CanToggle(_isUpperButtonActive)) return;

            _isUpperButtonActive = !_isUpperButtonActive;

            UpperImage.Source = new SvgImageSource(
                new Uri(_isUpperButtonActive ? "ms-appx:///Assets/Icons/A-activo.svg" : "ms-appx:///Assets/Icons/A-inactivo.svg"));

            GeneratePassword();
        }

        private void LowerButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CanToggle(_isLowerButtonActive)) return;
            
            _isLowerButtonActive = !_isLowerButtonActive;

            LowerImage.Source = new SvgImageSource(
                new Uri(_isLowerButtonActive ? "ms-appx:///Assets/Icons/a-min-activo.svg" : "ms-appx:///Assets/Icons/a-min-inactivo.svg"));

            GeneratePassword();
        }

        private void NumberButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CanToggle(_isNumberButtonActive)) return;
            
            _isNumberButtonActive = !_isNumberButtonActive;

            NumberImage.Source = new SvgImageSource(
                new Uri(_isNumberButtonActive ? "ms-appx:///Assets/Icons/1-activo.svg" : "ms-appx:///Assets/Icons/1-inactivo.svg"));

            GeneratePassword();
        }

        private void SymbolButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CanToggle(_isSymbolButtonActive)) return;
            
            _isSymbolButtonActive = !_isSymbolButtonActive;

            SymbolImage.Source = new SvgImageSource(
                new Uri(_isSymbolButtonActive ? "ms-appx:///Assets/Icons/simbolo-activo.svg" : "ms-appx:///Assets/Icons/simbolo-inactivo.svg"));

            GeneratePassword();
        }
    }
}
