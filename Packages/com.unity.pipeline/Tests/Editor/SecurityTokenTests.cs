using NUnit.Framework;
using Unity.Pipeline.Security;

namespace Unity.Pipeline.Tests.Editor
{
    /// <summary>
    /// Tests for security token generation and comparison.
    /// </summary>
    class SecurityTokenTests
    {
        private SessionTokenStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Store = new SessionTokenStore("Unity.Pipeline.Tests.SecurityToken");
            m_Store.ClearCache();
        }

        [TearDown]
        public void TearDown() => m_Store.ClearCache();

        [Test]
        public void TestRotation_LeavesEditorSessionIntact()
        {
            var live = SecurityTokenManager.GetOrCreateToken();
            m_Store.RotateToken();
            m_Store.ClearCache();
            Assert.IsTrue(SecurityTokenManager.ConstantTimeEquals(live, SecurityTokenManager.GetOrCreateToken()),
                "Token tests must preserve the Editor session used by the CLI.");
            Assert.IsTrue(SecurityTokenManager.ConstantTimeEquals(live,
                UnityEditor.SessionState.GetString(SecurityTokenManager.SessionStateKey, string.Empty)),
                "The live session must also survive the next domain reload.");
        }

        [Test]
        public void GetOrCreateToken_FirstCall_GeneratesToken()
        {
            var token = m_Store.GetOrCreateToken();

            Assert.IsNotNull(token, "Token should not be null");
            Assert.IsNotEmpty(token, "Token should not be empty");
            Assert.GreaterOrEqual(token.Length, 32, "Token should be at least 32 characters (256-bit base64)");
        }

        [Test]
        public void GetOrCreateToken_SecondCall_ReturnsSameToken()
        {
            var firstToken = m_Store.GetOrCreateToken();
            var secondToken = m_Store.GetOrCreateToken();

            Assert.AreEqual(firstToken, secondToken, "Should return the same token on subsequent calls");
        }

        [Test]
        public void ClearCache_AfterTokenGeneration_GeneratesDifferentToken()
        {
            var originalToken = m_Store.GetOrCreateToken();

            m_Store.ClearCache();
            var newToken = m_Store.GetOrCreateToken();

            Assert.IsNotNull(newToken);
            Assert.AreNotEqual(originalToken, newToken, "A fresh token should be generated after the cache is cleared");
        }

        [Test]
        public void GetOrCreateToken_AfterSimulatedDomainReload_ReturnsSameToken()
        {
            var before = m_Store.GetOrCreateToken();

            // A domain reload clears in-memory statics but leaves SessionState intact.
            m_Store.ResetInMemoryCacheForTests();
            var after = m_Store.GetOrCreateToken();

            Assert.AreEqual(before, after,
                "Token must survive a domain reload (rehydrated from SessionState) so long-lived clients don't get 401.");
        }

        [Test]
        public void ClearCache_ThenSimulatedReload_GeneratesDifferentToken()
        {
            var original = m_Store.GetOrCreateToken();

            // Explicit rotation erases the persisted copy, so even the reload rehydrate path
            // cannot bring the old token back.
            m_Store.ClearCache();
            m_Store.ResetInMemoryCacheForTests();
            var rotated = m_Store.GetOrCreateToken();

            Assert.AreNotEqual(original, rotated,
                "ClearCache must erase the persisted token so a fresh one is generated, not rehydrated.");
        }

        [Test]
        public void RotateToken_GeneratesNewTokenAndPersistsIt()
        {
            var original = m_Store.GetOrCreateToken();

            var rotated = m_Store.RotateToken();

            Assert.AreNotEqual(original, rotated, "RotateToken should produce a new token.");
            Assert.AreEqual(rotated, m_Store.GetOrCreateToken(),
                "The rotated token should be the one served on subsequent calls.");

            // And it must survive a subsequent domain reload like any session token.
            m_Store.ResetInMemoryCacheForTests();
            Assert.AreEqual(rotated, m_Store.GetOrCreateToken(),
                "The rotated token should persist across domain reloads.");
        }

        [Test]
        public void GetOrCreateToken_WarmedThenConcurrentReads_AreConsistent()
        {
            // Warm on the main thread, then hammer the fast path from background threads — warmed
            // reads must be consistent and must not touch SessionState off-thread.
            var expected = m_Store.GetOrCreateToken();
            Assert.IsNotEmpty(expected);

            var results = new System.Collections.Concurrent.ConcurrentBag<string>();
            System.Threading.Tasks.Parallel.For(0, 32, _ => results.Add(m_Store.GetOrCreateToken()));

            Assert.AreEqual(32, results.Count);
            CollectionAssert.AreEquivalent(System.Linq.Enumerable.Repeat(expected, 32), results,
                "All concurrent reads should return the single warmed token.");
        }

        [Test]
        public void ConstantTimeEquals_IdenticalTokens_ReturnsTrue()
        {
            var token = m_Store.GetOrCreateToken();
            Assert.IsTrue(SecurityTokenManager.ConstantTimeEquals(token, token));
        }

        [Test]
        public void ConstantTimeEquals_DifferentTokens_ReturnsFalse()
        {
            var token = m_Store.GetOrCreateToken();
            Assert.IsFalse(SecurityTokenManager.ConstantTimeEquals(token, "not-the-token"));
        }

        [TestCase(null, TestName = "ConstantTimeEquals_NullToken_ReturnsFalse")]
        [TestCase("", TestName = "ConstantTimeEquals_EmptyToken_ReturnsFalse")]
        public void ConstantTimeEquals_NullOrEmpty_ReturnsFalse(string token)
        {
            var expected = m_Store.GetOrCreateToken();
            Assert.IsFalse(SecurityTokenManager.ConstantTimeEquals(token, expected));
        }
    }
}
