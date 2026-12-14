using System;
using System.Security.Cryptography;

namespace DiGi.User.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the secret of a new personal access token: <see cref="Constants.AccessToken.Prefix"/> followed by <see cref="Constants.AccessToken.SecretByteCount"/> cryptographically random bytes as unpadded Base64url.
        /// <para>The secret is shown to its owner once and never stored; only <see cref="Query.AccessTokenHash(string?)"/> of it is.</para>
        /// </summary>
        /// <returns>The secret.</returns>
        public static string UserAccessTokenString()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(Constants.AccessToken.SecretByteCount);

            string base64Url = System.Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

            return Constants.AccessToken.Prefix + base64Url;
        }
    }
}
