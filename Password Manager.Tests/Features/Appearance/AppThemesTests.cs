using Password_Manager.Common;
using Password_Manager.Features.Appearance;
using System.Text.RegularExpressions;

namespace Password_Manager.Tests.Features.Appearance
{
    [TestClass]
    public class AppThemesTests
    {
        [TestMethod]
        public void All_HaveDifferentIds()
        {
            int distinct = AppThemes.All.Select(theme => theme.Id).Distinct().Count();

            Assert.AreEqual(AppThemes.All.Count, distinct);
        }

        [TestMethod]
        public void All_NeverUseTheReservedSystemId()
        {
            Assert.IsFalse(AppThemes.All.Any(theme => theme.Id == AppThemes.SystemId));
        }

        [TestMethod]
        public void All_HaveANameAndValidHexColors()
        {
            // Si un tema nuevo se deja un color sin poner o mal escrito, esta prueba avisa.
            Regex hexColor = new("^#[0-9A-Fa-f]{6}$");

            foreach (AppTheme theme in AppThemes.All)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(theme.Id), "Id vacío");
                Assert.IsFalse(string.IsNullOrWhiteSpace(theme.Name), $"Tema {theme.Id}: nombre vacío");

                StringAssert.Matches(theme.PrimaryBackground, hexColor, $"Tema {theme.Id}: PrimaryBackground");
                StringAssert.Matches(theme.SecondaryBackground, hexColor, $"Tema {theme.Id}: SecondaryBackground");
                StringAssert.Matches(theme.TertiaryBackground, hexColor, $"Tema {theme.Id}: TertiaryBackground");
                StringAssert.Matches(theme.Text, hexColor, $"Tema {theme.Id}: Text");
            }
        }

        [TestMethod]
        public void LightAndDark_HaveTheRightBase()
        {
            Assert.AreEqual(ThemeBase.Light, AppThemes.Light.Base);
            Assert.AreEqual(ThemeBase.Dark, AppThemes.Dark.Base);
        }

        [TestMethod]
        public void Midnight_IsADarkTheme()
        {
            // Sus colores son oscuros: si la base fuera clara, los controles de Windows saldrían claros.
            Assert.AreEqual(ThemeBase.Dark, AppThemes.Midnight.Base);
            Assert.AreSame(AppThemes.Midnight, AppThemes.Find("midnight"));
        }

        [TestMethod]
        public void Find_WithKnownId_ReturnsTheTheme()
        {
            Assert.AreSame(AppThemes.Dark, AppThemes.Find("dark"));
        }

        [TestMethod]
        public void Find_WithUnknownOrEmptyId_ReturnsNull()
        {
            Assert.IsNull(AppThemes.Find("no-existe"));
            Assert.IsNull(AppThemes.Find(""));
            Assert.IsNull(AppThemes.Find(null));
            Assert.IsNull(AppThemes.Find(AppThemes.SystemId));
        }

        [TestMethod]
        public void Resolve_WithSystemId_FollowsWindows()
        {
            Assert.AreSame(AppThemes.Dark, AppThemes.Resolve(AppThemes.SystemId, systemIsDark: true));
            Assert.AreSame(AppThemes.Light, AppThemes.Resolve(AppThemes.SystemId, systemIsDark: false));
        }

        [TestMethod]
        public void Resolve_WithUnknownId_FallsBackToTheSystemTheme()
        {
            // Por ejemplo, un tema que se quitó en una versión nueva de la app.
            Assert.AreSame(AppThemes.Dark, AppThemes.Resolve("tema-borrado", systemIsDark: true));
            Assert.AreSame(AppThemes.Light, AppThemes.Resolve(null, systemIsDark: false));
        }

        [TestMethod]
        public void Resolve_WithChosenTheme_IgnoresWindows()
        {
            Assert.AreSame(AppThemes.Light, AppThemes.Resolve("light", systemIsDark: true));
            Assert.AreSame(AppThemes.Dark, AppThemes.Resolve("dark", systemIsDark: false));
        }
    }
}
