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
        public void Save_ThenLoad_ReturnsTheSameValues()
        {
            // La carpeta todavía no existe: Save debe crearla.
            bool saved = SettingsService.Save(new AppSettings { RememberedUsername = "Ñandú" });

            Assert.IsTrue(saved);
            Assert.AreEqual("Ñandú", SettingsService.Load().RememberedUsername);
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
