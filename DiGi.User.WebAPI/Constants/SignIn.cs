using System;

namespace DiGi.User.WebAPI.Constants
{
    /// <summary>
    /// The limits on sign-in attempts (21 §6). Which address they are counted against is decided by the shared
    /// rule (<see cref="DiGi.WebAPI.Constants.ClientAddress"/>, DiGi-Organization/DiGi.WebAPI#9).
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
    }
}
