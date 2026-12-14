namespace DiGi.User.WebAPI.Constants
{
    /// <summary>
    /// Holds the limits the user service applies to what a user may change about themselves.
    /// </summary>
    public static class Default
    {
        /// <summary>
        /// The longest first or last name, in characters, that <c>POST /user/settings</c> accepts after trimming. A host page sets the same <c>maxlength</c> on its fields.
        /// </summary>
        public const int UserNameMaxLength = 100;
    }
}
