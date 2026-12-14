namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// The settings a signed-in user changes about themselves through <c>POST /user/settings</c>: today, their first and last name.
    /// <para>These two property names are the wire contract of that endpoint and must match <c>DiGi.User.WebAPI.UI.Classes.UserSettingsParameter</c>, which relays them over HTTP: nothing checks them at compile time, so diff them by hand whenever either moves (Coding - WebAPI Contracts, section 5).</para>
    /// <para>The email, the level and the credential are deliberately absent: the user is the one the bearer token names, and nothing here can change who that is or what they may do.</para>
    /// </summary>
    public class UserSettings
    {
        /// <summary> Gets or sets the first name; blank or null clears it. </summary>
        public string? FirstName { get; set; }

        /// <summary> Gets or sets the last name; blank or null clears it. </summary>
        public string? LastName { get; set; }
    }
}
