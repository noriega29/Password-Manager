using Microsoft.VisualStudio.TestTools.UnitTesting;
using Password_Manager.Services;

namespace Password_Manager.Tests.Services
{
    [TestClass]
    [DoNotParallelize]
    public class SessionServiceTests
    {
        private static byte[] NewKey() => Enumerable.Repeat((byte)7, 32).ToArray();

        [TestCleanup]
        public void Cleanup() => SessionService.End();

        [TestMethod]
        public void IsLoggedIn_WithoutStarting_IsFalse()
        {
            Assert.IsFalse(SessionService.IsLoggedIn);
            Assert.IsNull(SessionService.CurrentUsername);
        }

        [TestMethod]
        public void Start_SetsUserAndMarksSessionAsOpen()
        {
            SessionService.Start(3, "ana", NewKey());

            Assert.IsTrue(SessionService.IsLoggedIn);
            Assert.AreEqual(3, SessionService.CurrentUserId);
            Assert.AreEqual("ana", SessionService.CurrentUsername);
        }

        [TestMethod]
        public void End_ClearsTheSession()
        {
            SessionService.Start(3, "ana", NewKey());

            SessionService.End();

            Assert.IsFalse(SessionService.IsLoggedIn);
            Assert.IsNull(SessionService.CurrentUserId);
            Assert.IsNull(SessionService.CurrentUsername);
        }

        [TestMethod]
        public void End_ZeroesTheDataKey()
        {
            byte[] key = NewKey();
            SessionService.Start(3, "ana", key);

            SessionService.End();

            CollectionAssert.AreEqual(new byte[32], key);
        }

        [TestMethod]
        public void Start_WhenAlreadyLoggedIn_ZeroesThePreviousKey()
        {
            byte[] first = NewKey();
            SessionService.Start(1, "ana", first);

            SessionService.Start(2, "luis", NewKey());

            CollectionAssert.AreEqual(new byte[32], first);
            Assert.AreEqual("luis", SessionService.CurrentUsername);
        }

        [TestMethod]
        public void GetDataKey_WithoutSession_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => SessionService.GetDataKey());
        }

        [TestMethod]
        public void GetDataKey_WithSession_ReturnsTheKey()
        {
            SessionService.Start(1, "ana", NewKey());

            CollectionAssert.AreEqual(NewKey(), SessionService.GetDataKey());
        }

        [TestMethod]
        public void SessionChanged_IsRaisedOncePerChange()
        {
            int count = 0;
            Action handler = () => count++;
            SessionService.SessionChanged += handler;

            try
            {
                SessionService.Start(1, "ana", NewKey());
                SessionService.End();
                SessionService.End();
            }
            finally
            {
                SessionService.SessionChanged -= handler;
            }

            Assert.AreEqual(2, count);
        }
    }
}
