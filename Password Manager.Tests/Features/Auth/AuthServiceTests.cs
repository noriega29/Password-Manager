using Password_Manager.Data;
using Password_Manager.Data.Entities;
using Password_Manager.Security;
using Password_Manager.Features.Auth;
using Password_Manager.Tests.Common;

namespace Password_Manager.Tests.Features.Auth
{
    [TestClass]
    [DoNotParallelize]
    public class AuthServiceTests : DatabaseTestBase
    {
        private const string Username = "noriega29";
        private const string Password = "una contraseña larga de prueba";
        private const string OtherPassword = "otra contraseña distinta";
        private const string NewPassword = "una contraseña nueva y larga";

        // Registra una cuenta completa. Al terminar, la sesión queda abierta.
        // Devuelve el código de recuperación.
        private static string Register(string username = Username, string password = Password)
        {
            RegistrationResult result = AuthService.PrepareRegistration(username, password);
            Assert.IsTrue(result.Succeeded);

            string recoveryCode = result.Pending!.RecoveryCode;
            Assert.AreEqual(UsernameIssue.None, AuthService.CompleteRegistration(result.Pending));

            return recoveryCode;
        }

        // ---------- Registro ----------

        [TestMethod]
        public void Register_ThenLogout_ThenLogin_Works()
        {
            RegistrationResult result = AuthService.PrepareRegistration(Username, Password);
            Assert.IsTrue(result.Succeeded);

            Assert.AreEqual(UsernameIssue.None, AuthService.CompleteRegistration(result.Pending!));
            Assert.IsTrue(SessionService.IsLoggedIn);

            AuthService.Logout();
            Assert.IsFalse(SessionService.IsLoggedIn);

            // El nombre no distingue mayúsculas, y la sesión muestra el nombre tal como se guardó.
            Assert.IsTrue(AuthService.Login("NORIEGA29", Password));
            Assert.AreEqual("noriega29", SessionService.CurrentUsername);
        }

        [TestMethod]
        public void PrepareRegistration_DoesNotSaveAnything()
        {
            RegistrationResult result = AuthService.PrepareRegistration(Username, Password);

            Assert.IsTrue(result.Succeeded);
            Assert.IsFalse(SessionService.IsLoggedIn);

            using AppDbContext db = new AppDbContext();
            Assert.AreEqual(0, db.Users.Count());

            result.Pending!.Dispose();
        }

        [TestMethod]
        public void PrepareRegistration_InvalidNameAndPassword_ReturnsBothIssues()
        {
            RegistrationResult result = AuthService.PrepareRegistration("ab", "corta");

            Assert.IsFalse(result.Succeeded);
            Assert.AreEqual(UsernameIssue.TooShort, result.UsernameIssue);
            Assert.AreEqual(PasswordIssue.TooShort, result.PasswordIssue);
            Assert.IsNull(result.Pending);
        }

        [TestMethod]
        public void PrepareRegistration_TakenName_IgnoresCase()
        {
            Register("Noriega29");
            AuthService.Logout();

            RegistrationResult result = AuthService.PrepareRegistration("NORIEGA29", Password);

            Assert.IsFalse(result.Succeeded);
            Assert.AreEqual(UsernameIssue.Taken, result.UsernameIssue);
        }

        [TestMethod]
        public void CompleteRegistration_NameTakenMeanwhile_ReturnsTakenWithoutSession()
        {
            // Dos registros preparados con el mismo nombre: como aún no se guardó nada, ambos son válidos.
            RegistrationResult first = AuthService.PrepareRegistration(Username, Password);
            RegistrationResult second = AuthService.PrepareRegistration(Username, Password);
            Assert.IsTrue(first.Succeeded);
            Assert.IsTrue(second.Succeeded);

            Assert.AreEqual(UsernameIssue.None, AuthService.CompleteRegistration(first.Pending!));
            AuthService.Logout();

            // El segundo se encuentra con que el nombre ya fue tomado: lo rechaza el índice único.
            Assert.AreEqual(UsernameIssue.Taken, AuthService.CompleteRegistration(second.Pending!));
            Assert.IsFalse(SessionService.IsLoggedIn);
        }

        [TestMethod]
        public void CompleteRegistration_SavesExpectedData()
        {
            Register();

            using AppDbContext db = new AppDbContext();
            User user = db.Users.Single();

            Assert.AreEqual(Username, user.Username);
            Assert.AreEqual(KeyDerivation.DefaultIterations, user.PasswordKdfIterations);
            Assert.AreEqual(KeyDerivation.DefaultIterations, user.RecoveryKdfIterations);
            Assert.AreEqual(60, user.PasswordWrappedKey.Length);
            Assert.AreEqual(60, user.RecoveryWrappedKey.Length);
            Assert.AreEqual(user.Id, SessionService.CurrentUserId!.Value);
            Assert.IsTrue(Math.Abs((DateTime.UtcNow - user.CreatedAt).TotalMinutes) < 1);
        }

        [TestMethod]
        public void CompleteRegistration_UsedTwice_Throws()
        {
            RegistrationResult result = AuthService.PrepareRegistration(Username, Password);
            PendingRegistration pending = result.Pending!;

            AuthService.CompleteRegistration(pending);

            Assert.ThrowsExactly<InvalidOperationException>(() => AuthService.CompleteRegistration(pending));
        }

        // ---------- Inicio de sesión ----------

        [TestMethod]
        public void Login_WrongCredentials_ReturnsFalse()
        {
            Register();
            AuthService.Logout();

            Assert.IsFalse(AuthService.Login(Username, OtherPassword));
            Assert.IsFalse(AuthService.Login("nadie", Password));
            Assert.IsFalse(AuthService.Login("", Password));
            Assert.IsFalse(AuthService.Login(Username, ""));
            Assert.IsFalse(AuthService.Login(null, null));
            Assert.IsFalse(SessionService.IsLoggedIn);
        }

        [TestMethod]
        public void Login_OutdatedIterations_UpgradesOnlyThePasswordLock()
        {
            Register();

            // Copiamos la clave de datos antes de cerrar sesión, porque Logout borra la de la sesión.
            byte[] dataKey = (byte[])SessionService.GetDataKey().Clone();
            AuthService.Logout();

            // Dejamos la cerradura de la contraseña "antigua": solo 1.000 repeticiones.
            byte[] recoveryWrappedBefore;

            using (AppDbContext db = new AppDbContext())
            {
                User user = db.Users.Single();

                byte[] salt = KeyDerivation.GenerateSalt();
                byte[] weakKey = KeyDerivation.DeriveKey(Password, salt, 1000);

                user.PasswordKdfIterations = 1000;
                user.PasswordSalt = salt;
                user.PasswordWrappedKey = VaultCrypto.Encrypt(dataKey, weakKey);
                recoveryWrappedBefore = user.RecoveryWrappedKey;

                db.SaveChanges();
            }

            // Iniciar sesión funciona con la cerradura antigua...
            Assert.IsTrue(AuthService.Login(Username, Password));

            // ...y la deja actualizada, sin tocar la cerradura del código.
            using (AppDbContext db = new AppDbContext())
            {
                User user = db.Users.Single();

                Assert.AreEqual(KeyDerivation.DefaultIterations, user.PasswordKdfIterations);
                CollectionAssert.AreEqual(recoveryWrappedBefore, user.RecoveryWrappedKey);
            }

            // Y con la cerradura nueva se sigue pudiendo entrar.
            AuthService.Logout();
            Assert.IsTrue(AuthService.Login(Username, Password));

            System.Security.Cryptography.CryptographicOperations.ZeroMemory(dataKey);
        }

        // ---------- Recuperación ----------

        [TestMethod]
        public void BeginRecovery_WrongData_ReturnsNull()
        {
            string code = Register();
            AuthService.Logout();

            // Un código con forma válida, pero que no es el de esta cuenta.
            Assert.IsNull(AuthService.BeginRecovery(Username, RecoveryCode.Generate()));
            Assert.IsNull(AuthService.BeginRecovery("nadie", code));
            Assert.IsNull(AuthService.BeginRecovery(Username, "hola"));
            Assert.IsNull(AuthService.BeginRecovery(Username, ""));
            Assert.IsNull(AuthService.BeginRecovery(null, null));
            Assert.IsFalse(SessionService.IsLoggedIn);
        }

        [TestMethod]
        public void PrepareRecovery_DoesNotSaveAnythingNorOpenSession()
        {
            string oldCode = Register();
            AuthService.Logout();

            using PendingRecovery pending = AuthService.BeginRecovery(Username, oldCode)!;
            (PasswordIssue issue, PendingKeyChange? change) = AuthService.PrepareRecovery(pending, NewPassword);

            Assert.AreEqual(PasswordIssue.None, issue);
            Assert.IsNotNull(change);
            Assert.AreNotEqual(oldCode, change!.RecoveryCode);
            Assert.IsFalse(SessionService.IsLoggedIn);

            // Nada cambió: la contraseña vieja sigue valiendo y la nueva todavía no.
            Assert.IsFalse(AuthService.Login(Username, NewPassword));
            Assert.IsTrue(AuthService.Login(Username, Password));
        }

        [TestMethod]
        public void PrepareRecovery_WeakPassword_ReturnsIssueAndCanRetry()
        {
            string oldCode = Register();
            AuthService.Logout();

            using PendingRecovery pending = AuthService.BeginRecovery(Username, oldCode)!;

            (PasswordIssue weakIssue, PendingKeyChange? noChange) = AuthService.PrepareRecovery(pending, "corta");
            Assert.AreEqual(PasswordIssue.TooShort, weakIssue);
            Assert.IsNull(noChange);

            // La recuperación sigue pendiente: se puede intentar con otra contraseña.
            (PasswordIssue issue, PendingKeyChange? change) = AuthService.PrepareRecovery(pending, NewPassword);
            Assert.AreEqual(PasswordIssue.None, issue);
            Assert.IsNotNull(change);
        }

        [TestMethod]
        public void ConfirmKeyChange_AfterRecovery_AppliesChangesAndOpensSession()
        {
            string oldCode = Register();
            byte[] originalDataKey = (byte[])SessionService.GetDataKey().Clone();
            AuthService.Logout();

            // El usuario escribe el nombre en mayúsculas y el código en minúsculas y sin guiones.
            string typedCode = oldCode.Replace("-", "").ToLowerInvariant();
            PendingRecovery pending = AuthService.BeginRecovery("NORIEGA29", typedCode)!;

            (PasswordIssue issue, PendingKeyChange? change) = AuthService.PrepareRecovery(pending, NewPassword);
            Assert.AreEqual(PasswordIssue.None, issue);
            string newCode = change!.RecoveryCode;

            AuthService.ConfirmKeyChange(change);

            // Entra directamente a la sesión.
            Assert.IsTrue(SessionService.IsLoggedIn);
            Assert.AreEqual(Username, SessionService.CurrentUsername);
            AuthService.Logout();

            // La contraseña vieja ya no sirve; la nueva sí, y la clave de datos es la misma de siempre.
            Assert.IsFalse(AuthService.Login(Username, Password));
            Assert.IsTrue(AuthService.Login(Username, NewPassword));
            CollectionAssert.AreEqual(originalDataKey, SessionService.GetDataKey());
            AuthService.Logout();

            // El código viejo ya no sirve; el nuevo sí.
            Assert.IsNull(AuthService.BeginRecovery(Username, oldCode));
            using PendingRecovery? withNewCode = AuthService.BeginRecovery(Username, newCode);
            Assert.IsNotNull(withNewCode);
        }

        [TestMethod]
        public void ConfirmKeyChange_DisposedRecovery_FailsWithoutSaving()
        {
            string oldCode = Register();
            AuthService.Logout();

            PendingRecovery pending = AuthService.BeginRecovery(Username, oldCode)!;
            (_, PendingKeyChange? change) = AuthService.PrepareRecovery(pending, NewPassword);

            // Lo que la pantalla NO debe hacer: descartar la recuperación antes de confirmar.
            pending.Dispose();

            Assert.ThrowsExactly<InvalidOperationException>(() => AuthService.ConfirmKeyChange(change!));
            Assert.IsFalse(SessionService.IsLoggedIn);

            // No se guardó nada: la contraseña vieja sigue valiendo y la nueva no.
            Assert.IsFalse(AuthService.Login(Username, NewPassword));
            Assert.IsTrue(AuthService.Login(Username, Password));
        }

        // ---------- Cuenta: cambiar contraseña ----------

        [TestMethod]
        public void ChangePassword_Correct_ChangesOnlyThePassword()
        {
            string oldCode = Register();

            PasswordChangeResult result = AuthService.ChangePassword(Password, NewPassword);

            Assert.IsTrue(result.Succeeded);
            Assert.IsTrue(SessionService.IsLoggedIn);   // la sesión sigue abierta

            AuthService.Logout();
            Assert.IsFalse(AuthService.Login(Username, Password));
            Assert.IsTrue(AuthService.Login(Username, NewPassword));
            AuthService.Logout();

            // El código de recuperación no cambió y sigue sirviendo.
            using PendingRecovery? pending = AuthService.BeginRecovery(Username, oldCode);
            Assert.IsNotNull(pending);
        }

        [TestMethod]
        public void ChangePassword_WrongCurrentPassword_ChangesNothing()
        {
            Register();

            PasswordChangeResult result = AuthService.ChangePassword(OtherPassword, NewPassword);
            Assert.IsFalse(result.Succeeded);
            Assert.IsFalse(result.CurrentPasswordIsCorrect);
            Assert.AreEqual(PasswordIssue.None, result.NewPasswordIssue);

            // Si además la contraseña nueva es débil, se informan los dos problemas.
            PasswordChangeResult both = AuthService.ChangePassword(OtherPassword, "corta");
            Assert.IsFalse(both.CurrentPasswordIsCorrect);
            Assert.AreEqual(PasswordIssue.TooShort, both.NewPasswordIssue);

            Assert.IsFalse(AuthService.ChangePassword("", NewPassword).CurrentPasswordIsCorrect);
            Assert.IsFalse(AuthService.ChangePassword(null, NewPassword).CurrentPasswordIsCorrect);

            AuthService.Logout();
            Assert.IsFalse(AuthService.Login(Username, NewPassword));
            Assert.IsTrue(AuthService.Login(Username, Password));
        }

        [TestMethod]
        public void ChangePassword_WeakNewPassword_ChangesNothing()
        {
            Register();

            PasswordChangeResult result = AuthService.ChangePassword(Password, "corta");

            Assert.IsFalse(result.Succeeded);
            Assert.IsTrue(result.CurrentPasswordIsCorrect);
            Assert.AreEqual(PasswordIssue.TooShort, result.NewPasswordIssue);

            AuthService.Logout();
            Assert.IsTrue(AuthService.Login(Username, Password));
        }

        [TestMethod]
        public void AccountOperations_WithoutSession_Throw()
        {
            Assert.IsFalse(SessionService.IsLoggedIn);

            Assert.ThrowsExactly<InvalidOperationException>(() => AuthService.ChangePassword(Password, NewPassword));
            Assert.ThrowsExactly<InvalidOperationException>(() => AuthService.PrepareNewRecoveryCode(Password));
        }

        // ---------- Cuenta: código de recuperación nuevo ----------

        [TestMethod]
        public void NewRecoveryCode_AfterConfirm_ReplacesTheOldCode()
        {
            string oldCode = Register();

            PendingKeyChange? change = AuthService.PrepareNewRecoveryCode(Password);
            Assert.IsNotNull(change);
            Assert.AreNotEqual(oldCode, change!.RecoveryCode);

            // Antes de confirmar, el código viejo sigue valiendo.
            using (PendingRecovery? stillWorks = AuthService.BeginRecovery(Username, oldCode))
            {
                Assert.IsNotNull(stillWorks);
            }

            AuthService.ConfirmKeyChange(change);
            Assert.IsTrue(SessionService.IsLoggedIn);   // la sesión sigue abierta

            // Ahora solo sirve el código nuevo.
            Assert.IsNull(AuthService.BeginRecovery(Username, oldCode));
            using (PendingRecovery? works = AuthService.BeginRecovery(Username, change.RecoveryCode))
            {
                Assert.IsNotNull(works);
            }

            // La contraseña no cambió.
            AuthService.Logout();
            Assert.IsTrue(AuthService.Login(Username, Password));
        }

        [TestMethod]
        public void PrepareNewRecoveryCode_WrongPassword_ReturnsNull()
        {
            Register();

            Assert.IsNull(AuthService.PrepareNewRecoveryCode(OtherPassword));
            Assert.IsNull(AuthService.PrepareNewRecoveryCode(""));
            Assert.IsNull(AuthService.PrepareNewRecoveryCode(null));
        }
    }
}
