namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// The body of <c>POST user/assistant/usage</c>: the messages the web server served today on a model, added to today's count. The route answers with the totals of the day.
    /// </summary>
    public class AssistantUsageParameter
    {
        /// <summary>
        /// Gets or sets whether the messages ran on the user's own model; false counts the messages on DiGi's model.
        /// </summary>
        public bool OwnModel { get; set; }

        /// <summary>
        /// Gets or sets the number of messages to add; a negative number is refused.
        /// </summary>
        public int Messages { get; set; }

        /// <summary>
        /// Gets or sets the number of tokens to add; a negative number is refused.
        /// </summary>
        public long Tokens { get; set; }
    }
}
