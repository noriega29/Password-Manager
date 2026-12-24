using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Password_Manager.Common;
using Password_Manager.Features.Auth;
using Password_Manager.Features.Settings;

namespace Password_Manager.Features.Generator;

public sealed partial class GeneratorSettingsPage : Page
{
    private readonly AppSettings _settings;

    // De quién son los ajustes que muestra esta pantalla (null = sin sesión).
    private readonly int? _ownerId = SessionService.CurrentUserId;

    // Cuánto se espera sin cambios en el deslizador antes de guardar.
    private static readonly TimeSpan SaveDelay = TimeSpan.FromMilliseconds(400);

    private readonly DispatcherQueueTimer _saveTimer;

    public GeneratorSettingsPage()
    {
        InitializeComponent();

        _settings = PreferencesService.Load();

        _saveTimer = DispatcherQueue.CreateTimer();
        _saveTimer.Interval = SaveDelay;
        _saveTimer.IsRepeating = false;
        _saveTimer.Tick += SaveTimer_Tick;

        // Primero se ponen los valores y recién después se escuchan los controles:
        // así poner los valores iniciales no cuenta como un cambio del usuario.
        LengthSlider.Value = _settings.GeneratorLength;
        UppercaseCheckBox.IsChecked = _settings.GeneratorUppercase;
        LowercaseCheckBox.IsChecked = _settings.GeneratorLowercase;
        NumbersCheckBox.IsChecked = _settings.GeneratorNumbers;
        SymbolsCheckBox.IsChecked = _settings.GeneratorSymbols;

        LengthSlider.ValueChanged += LengthSlider_ValueChanged;

        UppercaseCheckBox.Checked += TypeCheckBox_Changed;
        UppercaseCheckBox.Unchecked += TypeCheckBox_Changed;
        LowercaseCheckBox.Checked += TypeCheckBox_Changed;
        LowercaseCheckBox.Unchecked += TypeCheckBox_Changed;
        NumbersCheckBox.Checked += TypeCheckBox_Changed;
        NumbersCheckBox.Unchecked += TypeCheckBox_Changed;
        SymbolsCheckBox.Checked += TypeCheckBox_Changed;
        SymbolsCheckBox.Unchecked += TypeCheckBox_Changed;

        UpdateCheckBoxes();

        // Si el usuario sale de la pantalla antes de que termine la espera, se guarda igual.
        Unloaded += GeneratorSettingsPage_Unloaded;
    }

    private void LengthSlider_ValueChanged(object sender, RangeBaseValueChangedEventArgs e)
    {
        _settings.GeneratorLength = (int)e.NewValue;

        // El Generador adopta el valor al instante, aunque todavía no se haya guardado.
        GeneratorState.Apply(_settings);

        // Cada cambio reinicia la espera: solo se guarda cuando el usuario se detiene.
        _saveTimer.Stop();
        _saveTimer.Start();
    }

    private void TypeCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        _settings.GeneratorUppercase = UppercaseCheckBox.IsChecked == true;
        _settings.GeneratorLowercase = LowercaseCheckBox.IsChecked == true;
        _settings.GeneratorNumbers = NumbersCheckBox.IsChecked == true;
        _settings.GeneratorSymbols = SymbolsCheckBox.IsChecked == true;

        UpdateCheckBoxes();

        GeneratorState.Apply(_settings);

        // Un clic es un cambio completo: no hay nada que esperar.
        SaveGeneratorSettings();
    }

    private void SaveTimer_Tick(DispatcherQueueTimer sender, object args)
    {
        SaveGeneratorSettings();
    }

    private void GeneratorSettingsPage_Unloaded(object sender, RoutedEventArgs e)
    {
        if (!_saveTimer.IsRunning) return;

        _saveTimer.Stop();
        SaveGeneratorSettings();
    }

    // Si queda una sola casilla marcada, esa se desactiva: así nunca se apagan todos los tipos.
    private void UpdateCheckBoxes()
    {
        CheckBox[] boxes = { UppercaseCheckBox, LowercaseCheckBox, NumbersCheckBox, SymbolsCheckBox };

        int activeCount = boxes.Count(box => box.IsChecked == true);

        foreach (CheckBox box in boxes)
        {
            box.IsEnabled = !(activeCount == 1 && box.IsChecked == true);
        }
    }

    // Guarda solo los cinco ajustes del generador, partiendo del archivo tal como está ahora.
    private void SaveGeneratorSettings()
    {
        // Si la sesión cambió, este guardado ya no corresponde: se descarta.
        if (_ownerId != SessionService.CurrentUserId) return;

        AppSettings current = PreferencesService.Load();

        current.GeneratorLength = _settings.GeneratorLength;
        current.GeneratorUppercase = _settings.GeneratorUppercase;
        current.GeneratorLowercase = _settings.GeneratorLowercase;
        current.GeneratorNumbers = _settings.GeneratorNumbers;
        current.GeneratorSymbols = _settings.GeneratorSymbols;

        // Los ajustes son una comodidad: si no se pueden guardar, la app sigue igual.
        PreferencesService.Save(current);
    }
}
