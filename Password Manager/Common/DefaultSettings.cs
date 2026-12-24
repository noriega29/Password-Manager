using Password_Manager.Features.Appearance;

namespace Password_Manager.Common;

// Valores con los que arranca la app la primera vez y con los que empieza cada cuenta nueva.
public static class DefaultSettings
{
    public const bool SoundsMuted = false;
    public const int SoundVolume = 40;

    public const int GeneratorLength = 16;
    public const bool GeneratorUppercase = true;
    public const bool GeneratorLowercase = true;
    public const bool GeneratorNumbers = true;
    public const bool GeneratorSymbols = false;

    public const string ThemeId = AppThemes.SystemId;
    public const string AccentId = AccentColors.SystemId;
}
