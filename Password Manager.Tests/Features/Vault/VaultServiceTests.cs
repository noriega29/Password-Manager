using Password_Manager.Data;
using Password_Manager.Data.Entities;
using Password_Manager.Features.Auth;
using Password_Manager.Features.Vault;
using Password_Manager.Security;
using Password_Manager.Tests.Common;

namespace Password_Manager.Tests.Features.Vault
{
    [TestClass]
    [DoNotParallelize]
    public class VaultServiceTests : DatabaseTestBase
    {
        [TestMethod]
        public void FindOrCreatePlatform_SameName_DoesNotDuplicate()
        {
            byte[] key = VaultCrypto.GenerateDataKey();
            using AppDbContext db = new AppDbContext();

            // La plataforma necesita un dueño que exista.
            User user = new User { Username = "prueba" };
            db.Users.Add(user);
            db.SaveChanges();

            Platform first = VaultService.FindOrCreatePlatform(db, user.Id, "Router de casa", key);
            Platform second = VaultService.FindOrCreatePlatform(db, user.Id, "router de CASA", key);

            Assert.AreEqual(first.Id, second.Id);
            Assert.AreEqual(1, db.Platforms.Count());
        }

        [TestMethod]
        public void AddEntry_SameSite_SharesThePlatform()
        {
            using AppDbContext db = new AppDbContext();
            User user = new User { Username = "prueba" };
            db.Users.Add(user);
            db.SaveChanges();

            byte[] key = VaultCrypto.GenerateDataKey();
            SessionService.Start(user.Id, user.Username, key);

            Assert.IsTrue(VaultService.AddEntry("matt", "clave1", "https://www.youtube.com/watch?v=1", null));
            Assert.IsTrue(VaultService.AddEntry("matt", "clave2", "youtube.com", "  "));

            Assert.AreEqual(1, db.Platforms.Count());
            Assert.AreEqual(2, db.PasswordEntries.Count());

            PasswordEntry entry = db.PasswordEntries.OrderBy(e => e.Id).First();
            Assert.AreEqual("clave1", VaultCrypto.DecryptText(entry.Password, key));
            Assert.IsNull(entry.Note);
        }

        [TestMethod]
        public void GetPlatforms_ReturnsSortedNamesWithCounts()
        {
            using AppDbContext db = new AppDbContext();
            User user = new User { Username = "prueba" };
            db.Users.Add(user);
            db.SaveChanges();

            SessionService.Start(user.Id, user.Username, VaultCrypto.GenerateDataKey());

            VaultService.AddEntry("matt", "clave1", "youtube.com", null);
            VaultService.AddEntry("otro", "clave2", "www.youtube.com", null);
            VaultService.AddEntry("matt", "clave3", "Netflix", null);

            List<PlatformSummary> platforms = VaultService.GetPlatforms();

            Assert.AreEqual(2, platforms.Count);
            Assert.AreEqual("Netflix", platforms[0].Name);
            Assert.AreEqual("youtube.com", platforms[1].Name);
            Assert.AreEqual("2 contraseñas", platforms[1].CountText);
        }

        [TestMethod]
        public void GetEntries_ReturnsOnlyTheOwnersEntries()
        {
            using AppDbContext db = new AppDbContext();
            User owner = new User { Username = "dueño" };
            User other = new User { Username = "otro" };
            db.Users.AddRange(owner, other);
            db.SaveChanges();

            SessionService.Start(owner.Id, owner.Username, VaultCrypto.GenerateDataKey());
            VaultService.AddEntry("matt", "clave1", "youtube.com", "mi nota");
            int platformId = VaultService.GetPlatforms()[0].Id;

            PasswordItem item = VaultService.GetEntries(platformId).Single();
            Assert.AreEqual("matt", item.Username);
            Assert.AreEqual("mi nota", item.Note);
            Assert.AreEqual("clave1", VaultService.GetPassword(item.Id));

            // Otra cuenta no puede ver esa plataforma.
            SessionService.Start(other.Id, other.Username, VaultCrypto.GenerateDataKey());
            Assert.AreEqual(0, VaultService.GetEntries(platformId).Count);
            Assert.IsNull(VaultService.GetPassword(item.Id));
        }

        [TestMethod]
        public void DeleteEntry_LastOne_RemovesThePlatform()
        {
            using AppDbContext db = new AppDbContext();
            User user = new User { Username = "prueba" };
            db.Users.Add(user);
            db.SaveChanges();

            SessionService.Start(user.Id, user.Username, VaultCrypto.GenerateDataKey());
            VaultService.AddEntry("matt", "clave1", "youtube.com", null);
            VaultService.AddEntry("otro", "clave2", "youtube.com", null);
            int platformId = VaultService.GetPlatforms()[0].Id;
            List<PasswordItem> items = VaultService.GetEntries(platformId);

            Assert.IsTrue(VaultService.DeleteEntry(items[0].Id));
            Assert.AreEqual(1, db.Platforms.Count());

            Assert.IsTrue(VaultService.DeleteEntry(items[1].Id));
            Assert.AreEqual(0, db.Platforms.Count());
        }

        [TestMethod]
        public void UpdateEntry_NewSite_MovesTheEntry()
        {
            using AppDbContext db = new AppDbContext();
            User user = new User { Username = "prueba" };
            db.Users.Add(user);
            db.SaveChanges();

            SessionService.Start(user.Id, user.Username, VaultCrypto.GenerateDataKey());
            VaultService.AddEntry("matt", "clave1", "youtube.com", null);
            int entryId = VaultService.GetEntries(VaultService.GetPlatforms()[0].Id)[0].Id;

            Assert.IsTrue(VaultService.UpdateEntry(entryId, "matt", "clave2", "github.com", null));

            PlatformSummary platform = VaultService.GetPlatforms().Single();
            Assert.AreEqual("github.com", platform.Name);
            Assert.AreEqual("clave2", VaultService.GetPassword(entryId));
        }
    }
}
