namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// The body of <c>POST user/accesstokens</c>: what the signed-in user asks a new personal access token to be.
    /// </summary>
    public class UserAccessTokenParameter
    {
        /// <summary>
        /// Gets or sets the label of the token, such as the name of the tool that will use it. Required.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the lifetime of the token in days, from 1 to <see cref="Constants.AccessToken.LifetimeDays_Maximum"/>, or to <see cref="Constants.AccessToken.LifetimeDays_Maximum_NodeRun"/> for a <see cref="DiGi.WebAPI.Constants.AccessTokenScope.NodeRun"/> token; null for <see cref="Constants.AccessToken.LifetimeDays_Default"/>, or for the scope's longest where that is shorter.
        /// </summary>
        public int? Days { get; set; }

        /// <summary>
        /// Gets or sets the scope of the token, one of <see cref="DiGi.WebAPI.Constants.AccessTokenScope"/>; null for <see cref="DiGi.WebAPI.Constants.AccessTokenScope.OrtoAreaRead"/>.
        /// </summary>
        public string? Scope { get; set; }
    }
}
