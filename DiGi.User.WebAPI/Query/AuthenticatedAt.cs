using System;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DiGi.User.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads when the user of a session last signed in with their password, from the <c>auth_time</c> claim of the validated token.
        /// </summary>
        /// <param name="claimsPrincipal">The identity the authentication middleware read from the token.</param>
        /// <returns>The time, or null when the token does not carry a readable one.</returns>
        public static DateTimeOffset? AuthenticatedAt(this ClaimsPrincipal? claimsPrincipal)
        {
            // The middleware renames the claim when it maps inbound claims, so both names are read.
            string? value = claimsPrincipal?.FindFirst(JwtRegisteredClaimNames.AuthTime)?.Value ?? claimsPrincipal?.FindFirst(ClaimTypes.AuthenticationInstant)?.Value;
            if (!long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out long seconds) || seconds > DateTimeOffset.MaxValue.ToUnixTimeSeconds())
            {
                return null;
            }

            return DateTimeOffset.FromUnixTimeSeconds(seconds);
        }
    }
}
