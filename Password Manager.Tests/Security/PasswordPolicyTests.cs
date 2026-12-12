using Microsoft.VisualStudio.TestTools.UnitTesting;
using Password_Manager.Security;

namespace Password_Manager.Tests.Security
{
    [TestClass]
    public class PasswordPolicyTests
    {
        [TestMethod]
        public void Check_ShorterThanMinimum_ReturnsTooShort()
        {
            foreach (string password in new[] { "", "abc123", "Xk9#mP2$vL1" })
            {
                Assert.AreEqual(
                    PasswordIssue.TooShort,
                    PasswordPolicy.Check(password),
                    $"Unexpected result for: '{password}'");
            }
        }

        [TestMethod]
        public void Check_ExactlyMinimumLength_ReturnsNone()
        {
            Assert.AreEqual(PasswordIssue.None, PasswordPolicy.Check("Xk9#mP2$vL1q"));
        }

        [TestMethod]
        public void Check_SingleRepeatedCharacter_ReturnsSingleRepeatedCharacter()
        {
            foreach (string password in new[] { "aaaaaaaaaaaa", "111111111111", new string(' ', 12) })
            {
                Assert.AreEqual(
                    PasswordIssue.SingleRepeatedCharacter,
                    PasswordPolicy.Check(password));
            }
        }

        [TestMethod]
        public void Check_CommonPasswords_ReturnsTooCommon()
        {
            foreach (string password in new[] { "123456789012", "Password1234", "QWERTY123456", "contraseña1234" })
            {
                Assert.AreEqual(
                    PasswordIssue.TooCommon,
                    PasswordPolicy.Check(password),
                    $"Unexpected result for: '{password}'");
            }
        }

        [TestMethod]
        public void Check_PassphraseWithSpaces_ReturnsNone()
        {
            Assert.AreEqual(
                PasswordIssue.None,
                PasswordPolicy.Check("correct horse battery staple"));
        }
    }
}
