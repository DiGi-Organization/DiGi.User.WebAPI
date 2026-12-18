using System;

namespace DiGi.User.WebAPI.Constants
{
    /// <summary>
    /// Holds constants describing user sessions, such as the lifetime of issued tokens.
    /// </summary>
    public static class Session
    {
        /// <summary>
        /// The lifetime of a token issued by login or refresh; a session token expires naturally after this duration.
        /// </summary>
        public static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(1);

        /// <summary>
        /// How long after the password was entered a session counts as fresh, in minutes. Changes that could hand the account's data or money to somebody else need a fresh session (<see cref="Query.IsSessionFresh(System.Security.Claims.ClaimsPrincipal?, int, DateTimeOffset?)"/>).
        /// </summary>
        public const int FreshMinutes = 60;

        /// <summary>
        /// The request header by which a DiGi host marks a call made for an AI model rather than by the user. It can only lower what a request may do.
        /// </summary>
        public const string SubjectHeaderName = "X-DiGi-Subject";
    }
}