using Password_Manager.Common;

namespace Password_Manager.Data.Entities
{
    // Ajustes de un usuario: una fila por cuenta.
    public class UserSettings
    {
        // Es a la vez la clave de esta tabla y el Id del usuario dueño.
        public int UserId { get; set; }

        public bool SoundsMuted { get; set; } = DefaultSettings.SoundsMuted;
        public int SoundVolume { get; set; } = DefaultSettings.SoundVolume;

        public int GeneratorLength { get; set; } = DefaultSettings.GeneratorLength;
        public bool GeneratorUppercase { get; set; } = DefaultSettings.GeneratorUppercase;
        public bool GeneratorLowercase { get; set; } = DefaultSettings.GeneratorLowercase;
        public bool GeneratorNumbers { get; set; } = DefaultSettings.GeneratorNumbers;
        public bool GeneratorSymbols { get; set; } = DefaultSettings.GeneratorSymbols;

        public string ThemeId { get; set; } = DefaultSettings.ThemeId;
        public string AccentId { get; set; } = DefaultSettings.AccentId;
    }
}
