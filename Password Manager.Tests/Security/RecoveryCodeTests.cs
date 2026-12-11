using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Password_Manager.Security;

namespace Password_Manager.Tests.Security
{
    [TestClass]
    public class RecoveryCodeTests
    {
        private const string ExpectedFormat = @"^[A-HJ-NP-Z2-9]{4}(-[A-HJ-NP-Z2-9]{4}){4}$";

        [TestMethod]
        public void Generate_ManyCodes_AllHaveTheExpectedFormat()
        {
            for (int i = 0; i < 1000; i++)
            {
                string code = RecoveryCode.Generate();

                Assert.IsTrue(Regex.IsMatch(code, ExpectedFormat), $"Unexpected code: {code}");
                Assert.IsTrue(RecoveryCode.IsValid(code), $"Code not valid: {code}");
            }
        }

        [TestMethod]
        public void Generate_TwiceInARow_ReturnsDifferentCodes()
        {
            Assert.AreNotEqual(RecoveryCode.Generate(), RecoveryCode.Generate());
        }

        [TestMethod]
        public void Normalize_IgnoresCaseSpacesAndHyphens()
        {
            string result = RecoveryCode.Normalize(" k7qm-2xpa 9trd-hw4n-6bjc ");

            Assert.AreEqual("K7QM2XPA9TRDHW4N6BJC", result);
        }

        [TestMethod]
        public void Normalize_WithAndWithoutHyphens_GivesSameResult()
        {
            string code = RecoveryCode.Generate();

            Assert.AreEqual(
                RecoveryCode.Normalize(code),
                RecoveryCode.Normalize(code.Replace("-", "").ToLowerInvariant()));
        }

        [TestMethod]
        public void IsValid_WrongLength_ReturnsFalse()
        {
            Assert.IsFalse(RecoveryCode.IsValid("K7QM-2XPA"));
            Assert.IsFalse(RecoveryCode.IsValid(""));
        }

        [TestMethod]
        public void IsValid_ForbiddenCharacters_ReturnsFalse()
        {
            foreach (string code in new[]
            {
                "0000-0000-0000-0000-0000",
                "OOOO-OOOO-OOOO-OOOO-OOOO",
                "1111-1111-1111-1111-1111",
                "IIII-IIII-IIII-IIII-IIII"
            })
            {
                Assert.IsFalse(RecoveryCode.IsValid(code), $"Should be invalid: {code}");
            }
        }
    }
}
