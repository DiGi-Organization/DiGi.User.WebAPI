namespace DiGi.User.WebAPI.Constants
{
    /// <summary>
    /// Holds the names of the assistant limits a request may name (<c>user/assistant/settings</c>).
    /// <para>The names are the keys of <see cref="DiGi.User.Create.AssistantSettingDefinitions()"/>; a new name there is added here beside it.</para>
    /// </summary>
    public static class AssistantSetting
    {
        /// <summary>
        /// The only key a user may set for their own account: the messages per day on their own model.
        /// </summary>
        public const string OwnMessagesPerDay = "assistant.ownMessagesPerDay";

        /// <summary>
        /// The key holding how many models one account may connect, read when one is added.
        /// </summary>
        public const string MaxOwnModels = "assistant.maxOwnModels";
    }
}
