using System;
using System.Security.Cryptography;
using System.Threading;
#if UNITY_EDITOR
using UnityEditor;
#endif
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace Unity.Pipeline.Security
{
    /// <summary>
    /// Manages the security token used to authorize Pipeline server requests. In the Editor the token
    /// is persisted in SessionState so it survives domain reloads (but dies with the editor process),
    /// keeping long-lived clients (MCP/IDE) authenticated instead of hitting 401 after every reload.
    /// Player builds use a per-process in-memory token. Published to the instance descriptor (port
    /// file) for CLI discovery; never written to a separate file.
    /// </summary>
#if UNITY_6000_5_OR_NEWER
    [NoAutoStaticsCleanup]
#endif
    static class SecurityTokenManager
    {
        internal const string SessionStateKey = "Unity.Pipeline.SecurityToken";
        private static readonly SessionTokenStore s_Live = new SessionTokenStore(SessionStateKey);

        public static string GetOrCreateToken() => s_Live.GetOrCreateToken();
        public static void ClearCache() => s_Live.ClearCache();
        public static string RotateToken() => s_Live.RotateToken();

        /// <summary>
        /// Compare two tokens in length-independent constant time to avoid leaking the expected
        /// token through comparison timing.
        /// </summary>
        /// <param name="a">First token.</param>
        /// <param name="b">Second token.</param>
        /// <returns>True if the tokens are equal.</returns>
        public static bool ConstantTimeEquals(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
                return false;

            var diff = a.Length ^ b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
                diff |= a[i] ^ b[i];

            return diff == 0;
        }
    }

    // One cache per SessionState key. Tests can exercise the same persistence and rotation
    // logic without changing the running server's credentials, even during a heartbeat.
    internal sealed class SessionTokenStore
    {
        private readonly string m_SessionStateKey;

        internal SessionTokenStore(string sessionStateKey)
        {
            m_SessionStateKey = sessionStateKey;
        }

        // Fast in-memory cache, warmed on the main thread at server start (see BasePipelineServer.Start)
        // so background auth reads a populated cache instead of touching SessionState off-thread.
        private volatile string m_CachedToken;

        // Guards the check-and-set so two threads can't race to generate a token on first access.
        private readonly object m_Lock = new object();

        // Thread that creates this store (the main thread, since the server warms on it at start).
        // SessionState is main-thread-only, so it is only touched when running on this thread.
        private readonly int m_MainThreadId = Thread.CurrentThread.ManagedThreadId;

        /// <summary>
        /// Get or create the session's security token. In the Editor it is persisted in SessionState so
        /// it survives domain reloads (regenerated only on editor restart or via <see cref="ClearCache"/>
        /// / <see cref="RotateToken"/>); player builds generate it once per process.
        /// </summary>
        /// <returns>The current session token.</returns>
        public string GetOrCreateToken()
        {
            // Fast path: read the warmed cache — no lock, no SessionState.
            var cached = m_CachedToken;
            if (!string.IsNullOrEmpty(cached))
                return cached;

            lock (m_Lock)
            {
                // Re-check: another thread may have generated the token while we waited on the lock;
                // regenerating here would overwrite (and invalidate) the token it just handed out.
                if (!string.IsNullOrEmpty(m_CachedToken))
                    return m_CachedToken;

#if UNITY_EDITOR
                // Main thread only: safe to touch SessionState (the warm path).
                if (Thread.CurrentThread.ManagedThreadId == m_MainThreadId)
                {
                    // Rehydrate a token from earlier this session (survives domain reloads).
                    var persisted = SessionState.GetString(m_SessionStateKey, string.Empty);
                    var mainToken = string.IsNullOrEmpty(persisted) ? GenerateSecureToken() : persisted;
                    if (string.IsNullOrEmpty(persisted))
                        SessionState.SetString(m_SessionStateKey, mainToken);
                    // Publish last so a fast-path reader sees either null (and locks) or the persisted token.
                    m_CachedToken = mainToken;
                    return m_CachedToken;
                }
#endif

                // Player builds; or Editor off the main thread with a cold cache, where we generate
                // in-memory rather than touch SessionState off-thread (which would throw/500).
                m_CachedToken = GenerateSecureToken();
                return m_CachedToken;
            }
        }

        /// <summary>
        /// Generate a cryptographically secure token.
        /// </summary>
        private static string GenerateSecureToken()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                var bytes = new byte[32]; // 256 bits
                rng.GetBytes(bytes);
                return Convert.ToBase64String(bytes);
            }
        }

        /// <summary>
        /// Clear the cached token (and the persisted SessionState copy) so the next call generates a
        /// fresh one. Used by tests and by <see cref="RotateToken"/>. Call on the main thread (touches
        /// SessionState).
        /// </summary>
        public void ClearCache()
        {
            lock (m_Lock)
            {
                m_CachedToken = null;
#if UNITY_EDITOR
                SessionState.EraseString(m_SessionStateKey);
#endif
            }
        }

        /// <summary>
        /// Force a new token and return it. Old-token revocation is immediate for request auth
        /// (GetToken validates live); the port file refreshes on the next heartbeat. Call on the main
        /// thread; a command exposing this must be MainThreadRequired and republish the descriptor.
        /// </summary>
        /// <returns>The new token.</returns>
        public string RotateToken()
        {
            ClearCache();
            return GetOrCreateToken();
        }

        /// <summary>
        /// Test-only: drop the in-memory cache but keep SessionState, to simulate a domain reload
        /// (statics cleared, SessionState survives).
        /// </summary>
        internal void ResetInMemoryCacheForTests()
        {
            m_CachedToken = null;
        }
    }
}
