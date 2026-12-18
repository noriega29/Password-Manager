using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Password_Manager.Services;

namespace Password_Manager.Views.Settings
{
    public sealed partial class AudioPage : Page
    {
        private readonly AppSettings _settings;

        // Cuánto se espera sin cambios en el deslizador antes de guardar y reproducir la muestra.
        private static readonly TimeSpan SaveDelay = TimeSpan.FromMilliseconds(400);

        private readonly DispatcherQueueTimer _saveTimer;

        public AudioPage()
        {
            InitializeComponent();

            _settings = SettingsService.Load();

            _saveTimer = DispatcherQueue.CreateTimer();
            _saveTimer.Interval = SaveDelay;
            _saveTimer.IsRepeating = false;
            _saveTimer.Tick += SaveTimer_Tick;

            // Primero se pone el valor y recién después se escucha el deslizador:
            // así poner el valor inicial no cuenta como un cambio del usuario.
            VolumeSlider.Value = _settings.SoundVolume;
            VolumeSlider.ValueChanged += VolumeSlider_ValueChanged;

            UpdateVolumeIcon();

            // Si el usuario sale de la pantalla antes de que termine la espera, se guarda igual.
            Unloaded += AudioPage_Unloaded;
        }

        private void VolumeButton_Click(object sender, RoutedEventArgs e)
        {
            _settings.SoundsMuted = !_settings.SoundsMuted;

            SoundService.Apply(_settings);
            UpdateVolumeIcon();
            SaveSoundSettings();

            // Al reactivar suena una muestra, para que el usuario oiga que volvió.
            if (!_settings.SoundsMuted)
            {
                SoundService.Play(SoundEffect.Copy);
            }
        }

        private void VolumeSlider_ValueChanged(object sender, RangeBaseValueChangedEventArgs e)
        {
            _settings.SoundVolume = (int)e.NewValue;

            // Mover el volumen indica que el usuario quiere oír: se reactivan los sonidos.
            _settings.SoundsMuted = false;

            // El volumen se aplica en vivo, mientras se arrastra.
            SoundService.Apply(_settings);
            UpdateVolumeIcon();

            // Cada cambio reinicia la espera: solo se guarda cuando el usuario se detiene.
            _saveTimer.Stop();
            _saveTimer.Start();
        }

        private void SaveTimer_Tick(DispatcherQueueTimer sender, object args)
        {
            SaveSoundSettings();

            // La muestra deja oír el volumen elegido. Si está en 0, Play no hace nada.
            SoundService.Play(SoundEffect.Copy);
        }

        private void AudioPage_Unloaded(object sender, RoutedEventArgs e)
        {
            if (!_saveTimer.IsRunning) return;

            _saveTimer.Stop();
            SaveSoundSettings();
        }

        // Muestra solo el ícono que corresponde al estado actual.
        private void UpdateVolumeIcon()
        {
            bool muted = _settings.SoundsMuted;
            int volume = _settings.SoundVolume;

            VolumeMuteIcon.Visibility = Show(muted);
            VolumeOffIcon.Visibility = Show(!muted && volume == 0);
            VolumeDownIcon.Visibility = Show(!muted && volume is >= 1 and <= 33);
            VolumeMiddleIcon.Visibility = Show(!muted && volume is >= 34 and <= 66);
            VolumeUpIcon.Visibility = Show(!muted && volume >= 67);

            ToolTipService.SetToolTip(VolumeButton, muted ? "Activar sonidos" : "Silenciar sonidos");
        }

        private static Visibility Show(bool condition)
        {
            return condition ? Visibility.Visible : Visibility.Collapsed;
        }

        // Guarda solo los dos ajustes de sonido, partiendo del archivo tal como está ahora.
        private void SaveSoundSettings()
        {
            AppSettings current = SettingsService.Load();

            current.SoundsMuted = _settings.SoundsMuted;
            current.SoundVolume = _settings.SoundVolume;

            // Los ajustes son una comodidad: si no se pueden guardar, la app sigue igual.
            SettingsService.Save(current);
        }
    }
}
