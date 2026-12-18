using Windows.Media.Core;
using Windows.Media.Playback;

namespace Password_Manager.Services
{
    // Cada sonido de la app tiene su nombre aquí.
    public enum SoundEffect
    {
        Copy
    }

    public static class SoundService
    {
        // Un reproductor por sonido, creado la primera vez que se usa y reutilizado después.
        private static readonly Dictionary<SoundEffect, MediaPlayer> Players = new();

        private static bool _muted;
        private static int _volume = 40;

        // Recibe los ajustes (al iniciar la app y cada vez que el usuario los cambie).
        public static void Apply(AppSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            _muted = settings.SoundsMuted;
            _volume = Math.Clamp(settings.SoundVolume, 0, 100);

            // El volumen se le da a los reproductores ahora, no justo antes de sonar:
            // así Windows ya lo aplicó cuando llega el momento de reproducir.
            foreach (MediaPlayer player in Players.Values)
            {
                player.Volume = _volume / 100.0;
            }
        }

        // Crea los reproductores por adelantado para que el primer sonido no tenga retraso.
        public static void Preload()
        {
            try
            {
                foreach (SoundEffect effect in Enum.GetValues<SoundEffect>())
                {
                    GetPlayer(effect);
                }
            }
            catch (Exception)
            {
                // Igual que en Play: un sonido nunca debe impedir que la app arranque.
            }
        }

        public static void Play(SoundEffect effect)
        {
            if (_muted || _volume == 0) return;

            try
            {
                MediaPlayer player = GetPlayer(effect);

                player.PlaybackSession.Position = TimeSpan.Zero;
                player.Play();
            }
            catch (Exception)
            {
                // Un sonido es una comodidad: si falla, la app sigue sin él.
            }
        }

        private static MediaPlayer GetPlayer(SoundEffect effect)
        {
            if (!Players.TryGetValue(effect, out MediaPlayer? player))
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Assets", "Sounds", GetFileName(effect));

                player = new MediaPlayer
                {
                    AutoPlay = false,
                    Volume = _volume / 100.0,
                    Source = MediaSource.CreateFromUri(new Uri(path))
                };

                Players[effect] = player;
            }

            return player;
        }

        private static string GetFileName(SoundEffect effect)
        {
            return effect switch
            {
                SoundEffect.Copy => "copy.wav",
                _ => throw new ArgumentOutOfRangeException(nameof(effect))
            };
        }
    }
}
