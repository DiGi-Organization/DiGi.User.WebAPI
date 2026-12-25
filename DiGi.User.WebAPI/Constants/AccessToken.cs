namespace DiGi.User.WebAPI.Constants
{
    /// <summary>
    /// Holds the limits of personal access tokens (<see cref="DiGi.User.Classes.UserAccessToken"/>).
    /// </summary>
    public static class AccessToken
    {
        /// <summary>
        /// The prefix of every personal access token secret. It tells a reader - and a secret scanner - what the string is, and lets a route tell a personal access token from a session JWT without parsing it.
        /// </summary>
        public const string Prefix = "digi_pat_";

        /// <summary>
        /// The number of random bytes behind each secret (256 bits), written as unpadded Base64url after <see cref="Prefix"/>.
        /// </summary>
        public const int SecretByteCount = 32;

        /// <summary>
        /// The most active (not revoked, not expired) personal access tokens one user may hold.
        /// </summary>
        public const int ActiveTokenCount_Maximum = 10;

        /// <summary>
        /// The lifetime, in days, of a token created without one, unless its scope allows less.
        /// </summary>
        public const int LifetimeDays_Default = 90;

        /// <summary>
        /// The longest lifetime, in days, a token can be created with. Every token expires.
        /// </summary>
        public const int LifetimeDays_Maximum = 365;

        /// <summary>
        /// The longest lifetime, in days, of a token that can start runs (<see cref="DiGi.WebAPI.Constants.AccessTokenScope.NodeRun"/>), and the lifetime of one created without a lifetime.
        /// </summary>
        public const int LifetimeDays_Maximum_NodeRun = 30;

        /// <summary>
        /// The longest name a token can be given, in characters.
        /// </summary>
        public const int NameMaxLength = 100;
    }
}
