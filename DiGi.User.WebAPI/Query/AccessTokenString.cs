using System;

namespace DiGi.User.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the personal access token secret from an <c>Authorization</c> header value: <c>Bearer</c> followed by a value carrying <see cref="Constants.AccessToken.Prefix"/>.
        /// <para>A session JWT, a header in another scheme, and a value without the prefix all answer null, so a route never sends a session token to the access token lookup.</para>
        /// </summary>
        /// <param name="authorizationHeader">The value of the request's <c>Authorization</c> header, or null.</param>
        /// <returns>The secret, or null.</returns>
        public static string? AccessTokenString(string? authorizationHeader)
        {
            const string prefix = "Bearer ";
            if (string.IsNullOrWhiteSpace(authorizationHeader) || !authorizationHeader.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            string value = authorizationHeader[prefix.Length..].Trim();
            if (!value.StartsWith(Constants.AccessToken.Prefix, StringComparison.Ordinal) || value.Length <= Constants.AccessToken.Prefix.Length)
            {
                return null;
            }

            return value;
        }
    }
}
