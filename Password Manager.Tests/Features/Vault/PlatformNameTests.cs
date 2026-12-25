using Password_Manager.Features.Vault;

namespace Password_Manager.Tests.Features.Vault
{
    [TestClass]
    public class PlatformNameTests
    {
        [TestMethod]
        public void FromSite_WebAddress_ReturnsDomain()
        {
            Assert.AreEqual("youtube.com", PlatformName.FromSite("https://www.youtube.com/watch?v=U92QJn8E9mM"));
            Assert.AreEqual("youtube.com", PlatformName.FromSite("www.youtube.com"));
            Assert.AreEqual("youtube.com", PlatformName.FromSite("  YouTube.com  "));
            Assert.AreEqual("login.live.com", PlatformName.FromSite("https://login.live.com"));
            Assert.AreEqual("192.168.1.1", PlatformName.FromSite("192.168.1.1/admin"));
        }

        [TestMethod]
        public void FromSite_NotAWebAddress_ReturnsTextAsWritten()
        {
            Assert.AreEqual("Router de casa", PlatformName.FromSite("  Router de casa  "));
            Assert.AreEqual("Netflix", PlatformName.FromSite("Netflix"));
            Assert.AreEqual("correo@hotmail.com", PlatformName.FromSite("correo@hotmail.com"));
            Assert.AreEqual("steam://open/games", PlatformName.FromSite("steam://open/games"));
        }
    }
}
