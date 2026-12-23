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
        /// The request header by which a DiGi host marks a call made for an AI model rather than by the user. It can only lower what a request may do.
        /// </summary>
        public const string SubjectHeaderName = "X-DiGi-Subject";

        /// <summary>
        /// The key of <c>HttpContext.Items</c> by which the token check tells the challenge that a session could not be checked, so it answers 503 rather than 401.
        /// </summary>
        public const string UnavailableItemKey = "DiGi.User.WebAPI.SessionUnavailable";
    }
}