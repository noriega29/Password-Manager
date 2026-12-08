using Microsoft.VisualStudio.TestTools.UnitTesting;
using Password_Manager.Security;

namespace Password_Manager.Tests.Security
{
    [TestClass]
    public class KeyDerivationTests
    {
        // Pocas iteraciones para que las pruebas sean rápidas
        private const int TestIterations = 1_000;

        private static byte[] Salt(byte value) => Enumerable.Repeat(value, 16).ToArray();

        [TestMethod]
        public void DeriveKey_SameInputs_ReturnsSameKey()
        {
            byte[] first = KeyDerivation.DeriveKey("my secret", Salt(1), TestIterations);
            byte[] second = KeyDerivation.DeriveKey("my secret", Salt(1), TestIterations);

            CollectionAssert.AreEqual(first, second);
        }

        [TestMethod]
        public void DeriveKey_DifferentSalt_ReturnsDifferentKey()
        {
            byte[] first = KeyDerivation.DeriveKey("my secret", Salt(1), TestIterations);
            byte[] second = KeyDerivation.DeriveKey("my secret", Salt(2), TestIterations);

            CollectionAssert.AreNotEqual(first, second);
        }

        [TestMethod]
        public void DeriveKey_DifferentSecret_ReturnsDifferentKey()
        {
            byte[] first = KeyDerivation.DeriveKey("my secret", Salt(1), TestIterations);
            byte[] second = KeyDerivation.DeriveKey("my secreT", Salt(1), TestIterations);

            CollectionAssert.AreNotEqual(first, second);
        }

        [TestMethod]
        public void DeriveKey_ReturnsKeyOfExpectedSize()
        {
            byte[] key = KeyDerivation.DeriveKey("my secret", Salt(1), TestIterations);

            Assert.AreEqual(KeyDerivation.KeySize, key.Length);
        }

        [TestMethod]
        public void DeriveKey_EquivalentUnicodeForms_ReturnsSameKey()
        {
            string composed = "caf\u00E9";
            string decomposed = "cafe\u0301";

            byte[] first = KeyDerivation.DeriveKey(composed, Salt(1), TestIterations);
            byte[] second = KeyDerivation.DeriveKey(decomposed, Salt(1), TestIterations);

            CollectionAssert.AreEqual(first, second);
        }

        [TestMethod]
        public void DeriveKey_MatchesKnownPbkdf2Vector()
        {
            // Resultado publicado de PBKDF2-HMAC-SHA256: "password", "salt", 1 iteración, 32 bytes
            byte[] key = KeyDerivation.DeriveKey("password", "salt"u8.ToArray(), 1);

            Assert.AreEqual(
                "120fb6cffcf8b32c43e7225256c4f837a86548c92ccc35480805987cb70be17b",
                Convert.ToHexString(key).ToLowerInvariant());
        }

        [TestMethod]
        public void DeriveKey_EmptySecret_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(
                () => KeyDerivation.DeriveKey("", Salt(1), TestIterations));
        }

        [TestMethod]
        public void GenerateSalt_ReturnsExpectedSizeAndDiffersEachTime()
        {
            byte[] first = KeyDerivation.GenerateSalt();
            byte[] second = KeyDerivation.GenerateSalt();

            Assert.AreEqual(KeyDerivation.SaltSize, first.Length);
            CollectionAssert.AreNotEqual(first, second);
        }
    }
}
