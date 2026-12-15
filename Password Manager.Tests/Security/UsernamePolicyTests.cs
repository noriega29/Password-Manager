using Password_Manager.Security;

namespace Password_Manager.Tests.Security
{
    [TestClass]
    public class UsernamePolicyTests
    {
        [TestMethod]
        public void Check_ValidNames_ReturnsNone()
        {
            Assert.AreEqual(UsernameIssue.None, UsernamePolicy.Check("noriega29"));
            Assert.AreEqual(UsernameIssue.None, UsernamePolicy.Check("José Pérez"));
            Assert.AreEqual(UsernameIssue.None, UsernamePolicy.Check("ñandú"));
            Assert.AreEqual(UsernameIssue.None, UsernamePolicy.Check("abc"));
        }

        [TestMethod]
        public void Check_TooShort_ReturnsTooShort()
        {
            Assert.AreEqual(UsernameIssue.TooShort, UsernamePolicy.Check(null));
            Assert.AreEqual(UsernameIssue.TooShort, UsernamePolicy.Check(""));
            Assert.AreEqual(UsernameIssue.TooShort, UsernamePolicy.Check("   "));
            Assert.AreEqual(UsernameIssue.TooShort, UsernamePolicy.Check("ab"));
            Assert.AreEqual(UsernameIssue.TooShort, UsernamePolicy.Check("  ab  "));
        }

        [TestMethod]
        public void Check_TooLong_ReturnsTooLongOnlyAboveTheLimit()
        {
            Assert.AreEqual(UsernameIssue.None, UsernamePolicy.Check(new string('a', 32)));
            Assert.AreEqual(UsernameIssue.TooLong, UsernamePolicy.Check(new string('a', 33)));
        }

        [TestMethod]
        public void Check_IgnoresSpacesAtTheEnds()
        {
            Assert.AreEqual(UsernameIssue.None, UsernamePolicy.Check("  ana  "));
            Assert.AreEqual("ana", UsernamePolicy.Clean("  ana  "));
        }

        [TestMethod]
        public void Check_ControlAndInvisibleCharacters_ReturnsInvalidCharacters()
        {
            Assert.AreEqual(UsernameIssue.InvalidCharacters, UsernamePolicy.Check("ana\tperez"));
            Assert.AreEqual(UsernameIssue.InvalidCharacters, UsernamePolicy.Check("ana\nperez"));
            Assert.AreEqual(UsernameIssue.InvalidCharacters, UsernamePolicy.Check("ana\u200Bperez"));
        }

        [TestMethod]
        public void Clean_NormalizesAccentedLettersToStandardForm()
        {
            // "e" + tilde suelta (dos caracteres) debe quedar como "é" (uno solo).
            Assert.AreEqual("\u00E9", UsernamePolicy.Clean("e\u0301"));
        }
    }
}
