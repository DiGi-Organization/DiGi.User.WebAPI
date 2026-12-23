namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// The body of <c>POST user/password/change</c>: the current password of the signed-in user, the new one, and what happens to their personal access tokens.
    /// <para>These property names are the wire contract of that route: a relay sends them over HTTP and nothing checks them at compile time (Coding - WebAPI Contracts, section 5).</para>
    /// <para>The account is not named here: it is the one the bearer token carries.</para>
    /// </summary>
    public class UserPasswordParameter
    {
        /// <summary>
        /// Gets or sets the password the account has now. Required.
        /// </summary>
        public string? CurrentPassword { get; set; }

        /// <summary>
        /// Gets or sets the password to set, checked by <see cref="PostgreSQL.Query.IsPasswordAcceptable(string?, string?)"/>. Required.
        /// </summary>
        public string? NewPassword { get; set; }

        /// <summary>
        /// Gets or sets whether the personal access tokens of the account end with the password; null, as when the body does not send it, ends them.
        /// </summary>
        public bool? EndAccessTokens { get; set; }
    }
}
