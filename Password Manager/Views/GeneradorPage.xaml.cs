using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Password_Manager.Services;

namespace Password_Manager.Views
{
    public sealed partial class GeneradorPage : Page
    {
        private readonly PasswordGenerator _generator = new();
        private int _copyCount;

        public GeneradorPage()
        {
            InitializeComponent();

            // Primero se ponen los valores y recién después se escucha el deslizador:
            // así poner el valor inicial no cuenta como un cambio del usuario.
            LengthSlider.Value = GeneratorState.Length;
            LengthSlider.ValueChanged += LengthSlider_ValueChanged;

            UpdateCharacterIcons();

            GeneratePassword();
        }

        private void GeneratePassword()
        {
            PasswordText.Text = _generator.Generate(
                GeneratorState.Length,
                GeneratorState.Uppercase,
                GeneratorState.Lowercase,
                GeneratorState.Numbers,
                GeneratorState.Symbols);

            UpdateStrength();
        }

        private void UpdateStrength()
        {
            int poolSize = _generator.GetPoolSize(
                GeneratorState.Uppercase,
                GeneratorState.Lowercase,
                GeneratorState.Numbers,
                GeneratorState.Symbols);

            double bits = PasswordStrength.CalculateBits(GeneratorState.Length, poolSize);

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

        // Pone los cuatro íconos de caracteres según lo que hay activo en GeneratorState.
        private void UpdateCharacterIcons()
        {
            UpperImage.Source = CharacterIcon("A", GeneratorState.Uppercase);
            LowerImage.Source = CharacterIcon("a-min", GeneratorState.Lowercase);
            NumberImage.Source = CharacterIcon("1", GeneratorState.Numbers);
            SymbolImage.Source = CharacterIcon("simbolo", GeneratorState.Symbols);
        }

        private static SvgImageSource CharacterIcon(string name, bool active)
        {
            string state = active ? "activo" : "inactivo";

            return new SvgImageSource(new Uri($"ms-appx:///Assets/Icons/{name}-{state}.svg"));
        }

        private bool CanToggle(bool isActive)
        {
            int activeCount = 0;

            if (GeneratorState.Uppercase) activeCount++;
            if (GeneratorState.Lowercase) activeCount++;
            if (GeneratorState.Numbers) activeCount++;
            if (GeneratorState.Symbols) activeCount++;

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
            if (ClipboardService.CopySensitiveText(PasswordText.Text))
            {
                SoundService.Play(SoundEffect.Copy);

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
            GeneratorState.Length = (int)e.NewValue;

            GeneratePassword();
        }

        private void UpperButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CanToggle(GeneratorState.Uppercase)) return;

            GeneratorState.Uppercase = !GeneratorState.Uppercase;

            UpdateCharacterIcons();
            GeneratePassword();
        }

        private void LowerButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CanToggle(GeneratorState.Lowercase)) return;

            GeneratorState.Lowercase = !GeneratorState.Lowercase;

            UpdateCharacterIcons();
            GeneratePassword();
        }

        private void NumberButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CanToggle(GeneratorState.Numbers)) return;

            GeneratorState.Numbers = !GeneratorState.Numbers;

            UpdateCharacterIcons();
            GeneratePassword();
        }

        private void SymbolButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CanToggle(GeneratorState.Symbols)) return;

            GeneratorState.Symbols = !GeneratorState.Symbols;

            UpdateCharacterIcons();
            GeneratePassword();
        }
    }
}
