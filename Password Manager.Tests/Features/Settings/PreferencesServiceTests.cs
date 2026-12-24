using Password_Manager.Common;
using Password_Manager.Data;
using Password_Manager.Data.Entities;
using Password_Manager.Features.Auth;
using Password_Manager.Features.Settings;
using Password_Manager.Tests.Common;

namespace Password_Manager.Tests.Features.Settings
{
    [TestClass]
    [DoNotParallelize]
    public class PreferencesServiceTests : DatabaseTestBase
    {
        // Crea un usuario directamente en la base y abre su sesión.
        // Se evita el registro real porque el cifrado es lento y aquí no se está probando.
        private static int StartSession(string username = "ana")
        {
            using AppDbContext db = new AppDbContext();

            User user = new User { Username = username };
            db.Users.Add(user);
            db.SaveChanges();

            SessionService.Start(user.Id, user.Username, new byte[32]);

            return user.Id;
        }

        [TestMethod]
        public void Save_WithoutSession_WritesTheLocalFile()
        {
            PreferencesService.Save(new AppSettings { SoundVolume = 75 });

            Assert.AreEqual(75, SettingsService.Load().SoundVolume);

            using AppDbContext db = new AppDbContext();
            Assert.IsFalse(db.UserSettings.Any());
        }

        [TestMethod]
        public void Load_UserWithoutRow_ReturnsDefaultsAndNotTheLocalOnes()
        {
            SettingsService.Save(new AppSettings { SoundVolume = 75 });
            StartSession();

            Assert.AreEqual(DefaultSettings.SoundVolume, PreferencesService.Load().SoundVolume);
        }

        [TestMethod]
        public void Save_WithSession_KeepsEveryValueAndDoesNotTouchTheLocalFile()
        {
            StartSession();

            // Todos distintos a los de por defecto: si falta copiar alguno, la prueba falla.
            PreferencesService.Save(new AppSettings
            {
                SoundsMuted = true,
                SoundVolume = 75,
                GeneratorLength = 30,
                GeneratorUppercase = false,
                GeneratorLowercase = false,
                GeneratorNumbers = false,
                GeneratorSymbols = true,
                ThemeId = "dark",
                AccentId = "prueba"
            });

            AppSettings loaded = PreferencesService.Load();

            Assert.IsTrue(loaded.SoundsMuted);
            Assert.AreEqual(75, loaded.SoundVolume);
            Assert.AreEqual(30, loaded.GeneratorLength);
            Assert.IsFalse(loaded.GeneratorUppercase);
            Assert.IsFalse(loaded.GeneratorLowercase);
            Assert.IsFalse(loaded.GeneratorNumbers);
            Assert.IsTrue(loaded.GeneratorSymbols);
            Assert.AreEqual("dark", loaded.ThemeId);
            Assert.AreEqual("prueba", loaded.AccentId);

            Assert.IsFalse(File.Exists(AppPaths.SettingsPath));
        }

        [TestMethod]
        public void Save_EachUserKeepsTheirOwnValues()
        {
            int anaId = StartSession("ana");
            PreferencesService.Save(new AppSettings { SoundVolume = 10 });
            PreferencesService.Save(new AppSettings { SoundVolume = 20 });

            StartSession("luis");
            PreferencesService.Save(new AppSettings { SoundVolume = 90 });

            using AppDbContext db = new AppDbContext();
            Assert.AreEqual(2, db.UserSettings.Count());
            Assert.AreEqual(20, db.UserSettings.Find(anaId)!.SoundVolume);
        }

        [TestMethod]
        public void Load_AfterLogout_ReturnsTheLocalValues()
        {
            SettingsService.Save(new AppSettings { SoundVolume = 75 });
            StartSession();
            PreferencesService.Save(new AppSettings { SoundVolume = 10 });

            SessionService.End();

            Assert.AreEqual(75, PreferencesService.Load().SoundVolume);
        }

        [TestMethod]
        public void DeletingTheUser_DeletesTheirSettings()
        {
            int userId = StartSession();
            PreferencesService.Save(new AppSettings());

            using AppDbContext db = new AppDbContext();
            db.Users.Remove(db.Users.Find(userId)!);
            db.SaveChanges();

            Assert.IsFalse(db.UserSettings.Any());
        }
    }
}
