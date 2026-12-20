using Password_Manager.Services;

namespace Password_Manager.Tests.Services
{
    // Estas pruebas cambian AppPaths.DataDirectory, que es estático (compartido por todo el programa):
    // si dos corrieran a la vez, se pisarían la carpeta entre sí.
    [DoNotParallelize]
    [TestClass]
    public class SettingsServiceTests
    {
        private string _originalDirectory = string.Empty;
        private string _tempDirectory = string.Empty;

        // Cada prueba trabaja en su propia carpeta temporal, sin tocar los datos reales.
        [TestInitialize]
        public void Setup()
        {
            _originalDirectory = AppPaths.DataDirectory;
            _tempDirectory = Path.Combine(Path.GetTempPath(), "PasswordManagerTests-" + Guid.NewGuid());

            AppPaths.DataDirectory = _tempDirectory;
        }

        [TestCleanup]
        public void Cleanup()
        {
            AppPaths.DataDirectory = _originalDirectory;

            if (Directory.Exists(_tempDirectory))
            {
                Directory.Delete(_tempDirectory, recursive: true);
            }
        }

        [TestMethod]
        public void Load_WithoutFile_ReturnsDefaults()
        {
            AppSettings settings = SettingsService.Load();

            Assert.IsNull(settings.RememberedUsername);
        }

        [TestMethod]
        public void Load_WithoutFile_SoundsAreOnAtFortyPercent()
        {
            AppSettings settings = SettingsService.Load();

            Assert.IsFalse(settings.SoundsMuted);
            Assert.AreEqual(40, settings.SoundVolume);
        }

        [TestMethod]
        public void Save_ThenLoad_KeepsSoundSettings()
        {
            SettingsService.Save(new AppSettings { SoundsMuted = true, SoundVolume = 35 });

            AppSettings loaded = SettingsService.Load();

            Assert.IsTrue(loaded.SoundsMuted);
            Assert.AreEqual(35, loaded.SoundVolume);
        }

        [TestMethod]
        public void Load_WithOldFileWithoutSoundFields_UsesDefaults()
        {
            // Un settings.json de antes de existir los sonidos.
            Directory.CreateDirectory(_tempDirectory);
            File.WriteAllText(AppPaths.SettingsPath, "{ \"RememberedUsername\": \"usuario\" }");

            AppSettings settings = SettingsService.Load();

            Assert.AreEqual("usuario", settings.RememberedUsername);
            Assert.IsFalse(settings.SoundsMuted);
            Assert.AreEqual(40, settings.SoundVolume);
        }

        [TestMethod]
        public void Load_WithoutFile_GeneratorStartsWithTheDefaultPreferences()
        {
            AppSettings settings = SettingsService.Load();

            Assert.AreEqual(16, settings.GeneratorLength);
            Assert.IsTrue(settings.GeneratorUppercase);
            Assert.IsTrue(settings.GeneratorLowercase);
            Assert.IsTrue(settings.GeneratorNumbers);
            Assert.IsFalse(settings.GeneratorSymbols);
        }

        [TestMethod]
        public void Save_ThenLoad_KeepsGeneratorSettings()
        {
            SettingsService.Save(new AppSettings
            {
                GeneratorLength = 24,
                GeneratorUppercase = false,
                GeneratorLowercase = true,
                GeneratorNumbers = false,
                GeneratorSymbols = true
            });

            AppSettings loaded = SettingsService.Load();

            Assert.AreEqual(24, loaded.GeneratorLength);
            Assert.IsFalse(loaded.GeneratorUppercase);
            Assert.IsTrue(loaded.GeneratorLowercase);
            Assert.IsFalse(loaded.GeneratorNumbers);
            Assert.IsTrue(loaded.GeneratorSymbols);
        }

        [TestMethod]
        public void Load_WithOldFileWithoutGeneratorFields_UsesDefaults()
        {
            // Un settings.json de antes de existir las preferencias del generador.
            Directory.CreateDirectory(_tempDirectory);
            File.WriteAllText(AppPaths.SettingsPath, "{ \"SoundVolume\": 55 }");

            AppSettings settings = SettingsService.Load();

            Assert.AreEqual(55, settings.SoundVolume);
            Assert.AreEqual(16, settings.GeneratorLength);
            Assert.IsTrue(settings.GeneratorUppercase);
            Assert.IsTrue(settings.GeneratorLowercase);
            Assert.IsTrue(settings.GeneratorNumbers);
            Assert.IsFalse(settings.GeneratorSymbols);
        }

        [TestMethod]
        public void Save_ThenLoad_ReturnsTheSameValues()
        {
            // La carpeta todavía no existe: Save debe crearla.
            bool saved = SettingsService.Save(new AppSettings { RememberedUsername = "Ñandú" });

            Assert.IsTrue(saved);
            Assert.AreEqual("Ñandú", SettingsService.Load().RememberedUsername);
        }

        [TestMethod]
        public void Load_WithoutFile_ThemeIsTheSystemOne()
        {
            AppSettings settings = SettingsService.Load();

            Assert.AreEqual("system", settings.ThemeId);
        }

        [TestMethod]
        public void Save_ThenLoad_KeepsTheTheme()
        {
            SettingsService.Save(new AppSettings { ThemeId = "dark" });

            AppSettings loaded = SettingsService.Load();

            Assert.AreEqual("dark", loaded.ThemeId);
        }

        [TestMethod]
        public void Load_WithOldFileWithoutTheme_UsesTheSystemTheme()
        {
            // Un settings.json de antes de existir los temas.
            Directory.CreateDirectory(_tempDirectory);
            File.WriteAllText(AppPaths.SettingsPath, "{ \"SoundVolume\": 55 }");

            AppSettings settings = SettingsService.Load();

            Assert.AreEqual(55, settings.SoundVolume);
            Assert.AreEqual("system", settings.ThemeId);
        }

        [TestMethod]
        public void Save_Twice_KeepsTheLastValueAndLeavesNoTemporaryFile()
        {
            SettingsService.Save(new AppSettings { RememberedUsername = "primero" });
            SettingsService.Save(new AppSettings { RememberedUsername = "segundo" });

            Assert.AreEqual("segundo", SettingsService.Load().RememberedUsername);
            Assert.IsFalse(File.Exists(AppPaths.SettingsPath + ".tmp"));
        }

        [TestMethod]
        public void Save_WithNull_ForgetsTheUsername()
        {
            SettingsService.Save(new AppSettings { RememberedUsername = "usuario" });
            SettingsService.Save(new AppSettings { RememberedUsername = null });

            Assert.IsNull(SettingsService.Load().RememberedUsername);
        }

        [TestMethod]
        public void Load_WithCorruptFile_ReturnsDefaults()
        {
            Directory.CreateDirectory(_tempDirectory);
            File.WriteAllText(AppPaths.SettingsPath, "{ esto no es json");

            AppSettings settings = SettingsService.Load();

            Assert.IsNull(settings.RememberedUsername);
        }
    }
}
