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

        /// <summary>
        /// The environment variable naming the web servers whose sign-in relay passes the browser's address on in
        /// <see cref="ClientAddressHeaderName"/> - a comma separated list of addresses, as the service resolves them
        /// after <see cref="TrustedProxiesEnvironmentVariable"/>: through Cloudflare, the public address the web
        /// server's requests leave from. Unset or empty means trust nobody, which is the default. An address that is
        /// also in <see cref="TrustedProxiesEnvironmentVariable"/> is never taken as a relay, so this needs the
        /// proxy set: without it every public request resolves to the reverse proxy and no relay can be told apart
        /// (DiGi-Organization/DiGi.User.WebAPI.UI#18).
        /// </summary>
        public const string TrustedRelaysEnvironmentVariable = "DIGI_TRUSTED_RELAYS";

        /// <summary>
        /// The request header in which a trusted relay names the browser it signs in for. A header of our own,
        /// because Cloudflare refuses a request that already carries <c>CF-Connecting-IP</c> (403, error 1000) and
        /// sets that header itself to the relay's address (DiGi-Organization/DiGi.User.WebAPI.UI#18).
        /// </summary>
        public const string ClientAddressHeaderName = "X-DiGi-Client-IP";
    }
}
