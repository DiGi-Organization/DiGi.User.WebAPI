using System;

namespace DiGi.User.WebAPI.Constants
{
    /// <summary>
    /// The limits on sign-in attempts and the rule for whose address they are counted against (21 §6).
    /// </summary>
    public static class SignIn
    {
        /// <summary>
        /// The failures allowed in <see cref="Window"/> for one account from one address together. The tenth
        /// failure in the window is answered with 429 rather than 401.
        /// </summary>
        public const int FailuresPerAccountAndAddress = 10;

        /// <summary>
        /// The failures allowed in <see cref="Window"/> for one address, whatever accounts are attempted from it.
        /// The fiftieth failure in the window is answered with 429 rather than 401.
        /// </summary>
        public const int FailuresPerAddress = 50;

        /// <summary>
        /// How long a failure stays counted. Nothing is locked: a window that has passed counts nothing, so an
        /// account is never disabled by failures and nobody can keep another user out beyond it.
        /// </summary>
        public static readonly TimeSpan Window = TimeSpan.FromMinutes(15);

        /// <summary>
        /// The environment variable naming the peers whose <c>CF-Connecting-IP</c> header is accepted - a comma
        /// separated list of addresses, as they appear in <c>Connection.RemoteIpAddress</c>. Unset or empty means
        /// trust nobody, which is the default: the header of any other request is ignored and its own address is
        /// counted. It is an environment variable rather than a committed file because it holds real addresses of
        /// the deployment (DiGi-Organization/DiGi.User.WebAPI#6).
        /// </summary>
        public const string TrustedProxiesEnvironmentVariable = "DIGI_TRUSTED_PROXIES";
    }
}
