namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// The body of <c>POST user/assistant/settings</c>: one assistant limit and the value the signed-in user gives their own account, or null to take it away.
    /// </summary>
    public class AssistantSettingParameter
    {
        /// <summary>
        /// Gets or sets the name of the key. Only <c>assistant.ownMessagesPerDay</c> may be set by a user; any other name is refused.
        /// </summary>
        public string? Key { get; set; }

        /// <summary>
        /// Gets or sets the new value of the account's own setting; null resets it, so the allowed value counts again. A value looser than the allowed one, or outside the range of the key, is refused.
        /// </summary>
        public long? Value { get; set; }
    }
}
