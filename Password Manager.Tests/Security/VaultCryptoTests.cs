using System.Security.Cryptography;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Password_Manager.Security;

namespace Password_Manager.Tests.Security
{
    [TestClass]
    public class VaultCryptoTests
    {
        private static readonly byte[] SampleData = "my secret password"u8.ToArray();

        [TestMethod]
        public void Decrypt_AfterEncrypt_ReturnsOriginalData()
        {
            byte[] key = VaultCrypto.GenerateDataKey();

            byte[] payload = VaultCrypto.Encrypt(SampleData, key);
            byte[] result = VaultCrypto.Decrypt(payload, key);

            CollectionAssert.AreEqual(SampleData, result);
        }

        [TestMethod]
        public void Encrypt_EmptyData_RoundTrips()
        {
            byte[] key = VaultCrypto.GenerateDataKey();

            byte[] payload = VaultCrypto.Encrypt([], key);
            byte[] result = VaultCrypto.Decrypt(payload, key);

            Assert.AreEqual(VaultCrypto.NonceSize + VaultCrypto.TagSize, payload.Length);
            Assert.AreEqual(0, result.Length);
        }

        [TestMethod]
        public void Encrypt_DataKey_Produces60Bytes()
        {
            byte[] wrappingKey = VaultCrypto.GenerateDataKey();
            byte[] dataKey = VaultCrypto.GenerateDataKey();

            byte[] wrapped = VaultCrypto.Encrypt(dataKey, wrappingKey);

            Assert.AreEqual(60, wrapped.Length);
        }

        [TestMethod]
        public void Encrypt_SameInputTwice_ProducesDifferentOutput()
        {
            byte[] key = VaultCrypto.GenerateDataKey();

            byte[] first = VaultCrypto.Encrypt(SampleData, key);
            byte[] second = VaultCrypto.Encrypt(SampleData, key);

            CollectionAssert.AreNotEqual(first, second);
        }

        [TestMethod]
        public void Decrypt_WrongKey_Throws()
        {
            byte[] payload = VaultCrypto.Encrypt(SampleData, VaultCrypto.GenerateDataKey());
            byte[] otherKey = VaultCrypto.GenerateDataKey();

            Assert.Throws<CryptographicException>(() => VaultCrypto.Decrypt(payload, otherKey));
        }

        [TestMethod]
        public void Decrypt_AnyAlteredByte_Throws()
        {
            byte[] key = VaultCrypto.GenerateDataKey();
            byte[] payload = VaultCrypto.Encrypt(SampleData, key);

            for (int i = 0; i < payload.Length; i++)
            {
                byte[] tampered = (byte[])payload.Clone();
                tampered[i] ^= 0x01;

                Assert.Throws<CryptographicException>(
                    () => VaultCrypto.Decrypt(tampered, key),
                    $"Byte {i} was altered but no error was thrown.");
            }
        }

        [TestMethod]
        public void Decrypt_TooShortData_Throws()
        {
            byte[] key = VaultCrypto.GenerateDataKey();

            Assert.Throws<CryptographicException>(() => VaultCrypto.Decrypt(new byte[10], key));
        }

        [TestMethod]
        public void Decrypt_MatchesKnownAesGcmVector()
        {
            // Vector de prueba publicado de AES-256-GCM:
            // clave de ceros, nonce de ceros y texto de 16 ceros
            byte[] key = new byte[32];
            byte[] payload = Convert.FromHexString(
                "000000000000000000000000" +
                "cea7403d4d606b6e074ec5d3baf39d18" +
                "d0d1c8a799996bf0265b98b5d48ab919");

            byte[] result = VaultCrypto.Decrypt(payload, key);

            CollectionAssert.AreEqual(new byte[16], result);
        }

        [TestMethod]
        public void GenerateDataKey_ReturnsKeyOfExpectedSizeAndDiffersEachTime()
        {
            byte[] first = VaultCrypto.GenerateDataKey();
            byte[] second = VaultCrypto.GenerateDataKey();

            Assert.AreEqual(KeyDerivation.KeySize, first.Length);
            CollectionAssert.AreNotEqual(first, second);
        }

        [TestMethod]
        public void DecryptText_ReturnsTheOriginalText()
        {
            byte[] key = VaultCrypto.GenerateDataKey();

            byte[] encrypted = VaultCrypto.EncryptText("Contraseña ñ 123", key);

            Assert.AreEqual("Contraseña ñ 123", VaultCrypto.DecryptText(encrypted, key));
        }
    }
}
