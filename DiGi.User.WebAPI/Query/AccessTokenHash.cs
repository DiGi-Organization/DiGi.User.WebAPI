using System;
using System.Security.Cryptography;
using System.Text;

namespace DiGi.User.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Hashes a personal access token secret for storage and lookup: SHA-256 of its UTF-8 bytes, as lowercase hex.
        /// <para>An unsalted hash is enough here, unlike for a password: the secret is 256 random bits, so it cannot be guessed from its hash, and an unsalted hash is what lets a presented token be found by one unique-index lookup.</para>
        /// </summary>
        /// <param name="accessToken">The secret, prefix included.</param>
        /// <returns>The hash, or null when the secret is null or blank.</returns>
        public static string? AccessTokenHash(string? accessToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                return null;
            }

            return System.Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(accessToken))).ToLowerInvariant();
        }
    }
}
