using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DiGi.User.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a signed JWT string identifying the given email, carrying a fresh JWT identifier (jti claim) and expiring after the session token lifetime.
        /// <para>Each call starts an independent session: the fresh jti makes the issued token individually revocable.</para>
        /// <para>The token's own age says nothing about when the user last entered their password, because a refresh issues a new one without it. That time travels in the <c>auth_time</c> claim: login sets it, a refresh copies it.</para>
        /// <para>Every token carries its issue time in the <c>iat</c> claim.</para>
        /// </summary>
        /// <param name="securityKeyManager">The security key manager providing the active signing key.</param>
        /// <param name="email">The email of the identity the token is issued for.</param>
        /// <param name="authenticatedAt">When the user entered their password, written as the <c>auth_time</c> claim; null writes none, and the session never counts as fresh.</param>
        /// <param name="issuedAt">The issue time written as the <c>iat</c> claim; null writes the present time. A password change passes its own moment, which the database clock may put a little ahead of this host's.</param>
        /// <returns>The signed token string, or null when the manager, its active key or the email is missing.</returns>
        public static string? TokenString(this DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, string? email, DateTimeOffset? authenticatedAt = null, DateTimeOffset? issuedAt = null)
        {
            if (securityKeyManager is null || string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            DiGi.WebAPI.Classes.SecurityKey? securityKey = securityKeyManager.GetActive();
            if (securityKey is null)
            {
                return null;
            }

            List<Claim> claims = [new Claim(ClaimTypes.Email, email), new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))];
            if (authenticatedAt is DateTimeOffset dateTimeOffset)
            {
                claims.Add(new Claim(JwtRegisteredClaimNames.AuthTime, dateTimeOffset.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Integer64));
            }

            JwtSecurityTokenHandler tokenHandler = new();
            SecurityTokenDescriptor tokenDescriptor = new()
            {
                Subject = new ClaimsIdentity(claims),
                IssuedAt = issuedAt?.UtcDateTime,
                Expires = DateTime.UtcNow.Add(Constants.Session.TokenLifetime),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(securityKey.GetBytes()), SecurityAlgorithms.HmacSha256Signature)
            };

            SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}