using Password_Manager.Security;

namespace Password_Manager.Tests.Security
{
    [TestClass]
    public class AccountCryptoTests
    {
        private const string Password = "una contraseña larga de prueba";
        private const string OtherPassword = "otra contraseña distinta";

        [TestMethod]
        public void Create_ReturnsKeysWithExpectedSizes()
        {
            NewAccountKeys account = AccountCrypto.Create(Password);

            Assert.AreEqual(32, account.DataKey.Length);
            Assert.AreEqual(KeyDerivation.DefaultIterations, account.Keys.PasswordKdfIterations);
            Assert.AreEqual(KeyDerivation.DefaultIterations, account.Keys.RecoveryKdfIterations);
            Assert.AreEqual(16, account.Keys.PasswordSalt.Length);
            Assert.AreEqual(16, account.Keys.RecoverySalt.Length);
            // nonce (12) + clave cifrada (32) + tag (16)
            Assert.AreEqual(60, account.Keys.PasswordWrappedKey.Length);
            Assert.AreEqual(60, account.Keys.RecoveryWrappedKey.Length);
            Assert.IsTrue(RecoveryCode.IsValid(account.RecoveryCode));
        }

        [TestMethod]
        public void Create_SamePasswordTwice_ProducesDifferentEverything()
        {
            NewAccountKeys first = AccountCrypto.Create(Password);
            NewAccountKeys second = AccountCrypto.Create(Password);

            CollectionAssert.AreNotEqual(first.DataKey, second.DataKey);
            CollectionAssert.AreNotEqual(first.Keys.PasswordSalt, second.Keys.PasswordSalt);
            CollectionAssert.AreNotEqual(first.Keys.PasswordWrappedKey, second.Keys.PasswordWrappedKey);
            Assert.AreNotEqual(first.RecoveryCode, second.RecoveryCode);
        }

        [TestMethod]
        public void PasswordAndRecoveryCode_OpenTheSameDataKey()
        {
            NewAccountKeys account = AccountCrypto.Create(Password);

            Assert.IsTrue(AccountCrypto.TryUnlockWithPassword(Password, account.Keys, out byte[]? keyFromPassword));
            Assert.IsTrue(AccountCrypto.TryUnlockWithRecoveryCode(account.RecoveryCode, account.Keys, out byte[]? keyFromCode));

            CollectionAssert.AreEqual(account.DataKey, keyFromPassword);
            CollectionAssert.AreEqual(account.DataKey, keyFromCode);
        }

        [TestMethod]
        public void TryUnlockWithPassword_WrongPassword_ReturnsFalse()
        {
            NewAccountKeys account = AccountCrypto.Create(Password);

            bool opened = AccountCrypto.TryUnlockWithPassword(OtherPassword, account.Keys, out byte[]? dataKey);

            Assert.IsFalse(opened);
            Assert.IsNull(dataKey);
        }

        [TestMethod]
        public void TryUnlockWithPassword_EmptyPassword_ReturnsFalse()
        {
            NewAccountKeys account = AccountCrypto.Create(Password);

            Assert.IsFalse(AccountCrypto.TryUnlockWithPassword("", account.Keys, out _));
        }

        [TestMethod]
        public void TryUnlockWithPassword_TamperedWrappedKey_ReturnsFalse()
        {
            NewAccountKeys account = AccountCrypto.Create(Password);

            byte[] tamperedKey = (byte[])account.Keys.PasswordWrappedKey.Clone();
            tamperedKey[20] ^= 0xFF;
            AccountKeyData tampered = account.Keys with { PasswordWrappedKey = tamperedKey };

            Assert.IsFalse(AccountCrypto.TryUnlockWithPassword(Password, tampered, out _));
        }

        [TestMethod]
        public void TryUnlockWithRecoveryCode_LowercaseWithoutHyphens_Works()
        {
            NewAccountKeys account = AccountCrypto.Create(Password);
            string typedByUser = account.RecoveryCode.Replace("-", "").ToLowerInvariant();

            Assert.IsTrue(AccountCrypto.TryUnlockWithRecoveryCode(typedByUser, account.Keys, out byte[]? dataKey));
            CollectionAssert.AreEqual(account.DataKey, dataKey);
        }

        [TestMethod]
        public void TryUnlockWithRecoveryCode_WrongCode_ReturnsFalse()
        {
            NewAccountKeys account = AccountCrypto.Create(Password);
            string anotherValidCode = RecoveryCode.Generate();

            Assert.IsFalse(AccountCrypto.TryUnlockWithRecoveryCode(anotherValidCode, account.Keys, out _));
        }

        [TestMethod]
        public void TryUnlockWithRecoveryCode_InvalidShape_ReturnsFalse()
        {
            NewAccountKeys account = AccountCrypto.Create(Password);

            Assert.IsFalse(AccountCrypto.TryUnlockWithRecoveryCode("hola", account.Keys, out _));
            Assert.IsFalse(AccountCrypto.TryUnlockWithRecoveryCode("ABCD-EFGH", account.Keys, out _));
            Assert.IsFalse(AccountCrypto.TryUnlockWithRecoveryCode("", account.Keys, out _));
            Assert.IsFalse(AccountCrypto.TryUnlockWithRecoveryCode(null!, account.Keys, out _));
        }

        [TestMethod]
        public void Unlock_UsesTheIterationsStoredForEachLock()
        {
            NewAccountKeys account = AccountCrypto.Create(Password);

            // Alteramos solo el número de la cerradura del código.
            AccountKeyData altered = account.Keys with { RecoveryKdfIterations = 1000 };

            Assert.IsTrue(AccountCrypto.TryUnlockWithPassword(Password, altered, out _));
            Assert.IsFalse(AccountCrypto.TryUnlockWithRecoveryCode(account.RecoveryCode, altered, out _));
        }

        [TestMethod]
        public void RewrapWithPassword_NewPasswordOpens_OldDoesNot_RecoveryLockUntouched()
        {
            NewAccountKeys account = AccountCrypto.Create(Password);

            AccountKeyData newKeys = AccountCrypto.RewrapWithPassword(account.DataKey, OtherPassword, account.Keys);

            // La contraseña nueva abre y es la misma clave de datos.
            Assert.IsTrue(AccountCrypto.TryUnlockWithPassword(OtherPassword, newKeys, out byte[]? dataKey));
            CollectionAssert.AreEqual(account.DataKey, dataKey);

            // La contraseña vieja ya no abre las claves nuevas.
            Assert.IsFalse(AccountCrypto.TryUnlockWithPassword(Password, newKeys, out _));

            // La cerradura del código quedó exactamente igual y sigue funcionando.
            Assert.AreEqual(account.Keys.RecoveryKdfIterations, newKeys.RecoveryKdfIterations);
            CollectionAssert.AreEqual(account.Keys.RecoverySalt, newKeys.RecoverySalt);
            CollectionAssert.AreEqual(account.Keys.RecoveryWrappedKey, newKeys.RecoveryWrappedKey);
            Assert.IsTrue(AccountCrypto.TryUnlockWithRecoveryCode(account.RecoveryCode, newKeys, out _));

            // El objeto original no se modificó.
            Assert.IsTrue(AccountCrypto.TryUnlockWithPassword(Password, account.Keys, out _));
        }

        [TestMethod]
        public void RewrapWithNewRecoveryCode_NewCodeOpens_OldDoesNot_PasswordLockUntouched()
        {
            NewAccountKeys account = AccountCrypto.Create(Password);

            (AccountKeyData newKeys, string newCode) = AccountCrypto.RewrapWithNewRecoveryCode(account.DataKey, account.Keys);

            // El código nuevo abre y es la misma clave de datos.
            Assert.AreNotEqual(account.RecoveryCode, newCode);
            Assert.IsTrue(AccountCrypto.TryUnlockWithRecoveryCode(newCode, newKeys, out byte[]? dataKey));
            CollectionAssert.AreEqual(account.DataKey, dataKey);

            // El código viejo ya no abre las claves nuevas.
            Assert.IsFalse(AccountCrypto.TryUnlockWithRecoveryCode(account.RecoveryCode, newKeys, out _));

            // La cerradura de la contraseña quedó igual y sigue funcionando.
            Assert.AreEqual(account.Keys.PasswordKdfIterations, newKeys.PasswordKdfIterations);
            CollectionAssert.AreEqual(account.Keys.PasswordSalt, newKeys.PasswordSalt);
            CollectionAssert.AreEqual(account.Keys.PasswordWrappedKey, newKeys.PasswordWrappedKey);
            Assert.IsTrue(AccountCrypto.TryUnlockWithPassword(Password, newKeys, out _));
        }
    }
}
