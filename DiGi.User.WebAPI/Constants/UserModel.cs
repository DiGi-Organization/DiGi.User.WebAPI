namespace DiGi.User.WebAPI.Constants
{
    /// <summary>
    /// Holds the limits of the AI models a user connects (<see cref="DiGi.User.Classes.UserModel"/>).
    /// </summary>
    public static class UserModel
    {
        /// <summary>
        /// The most connections one account may have.
        /// </summary>
        public const int Count_Maximum = 10;

        /// <summary>
        /// The longest name of a connection, in characters.
        /// </summary>
        public const int NameMaxLength = 60;

        /// <summary>
        /// The longest name of a model, in characters.
        /// </summary>
        public const int ModelMaxLength = 200;

        /// <summary>
        /// The longest name of a cloud service, in characters.
        /// </summary>
        public const int ProviderMaxLength = 60;

        /// <summary>
        /// The most characters of a key that may be stored in the clear.
        /// </summary>
        public const int KeyHintMaxLength = 4;

        /// <summary>
        /// The size of the nonce of an encrypted key, in bytes.
        /// </summary>
        public const int KeyNonceByteCount = 12;

        /// <summary>
        /// The size of the authentication tag at the end of an encrypted key, in bytes.
        /// </summary>
        public const int KeyTagByteCount = 16;

        /// <summary>
        /// The largest encrypted key, in bytes, the tag included.
        /// </summary>
        public const int KeyEncryptedByteCount_Maximum = 2048;

        /// <summary>
        /// The largest request body, in bytes, of every <c>POST</c> of the AI model and assistant routes. It holds the largest encrypted key as Base64 with room to spare; one over it is refused before it is read.
        /// </summary>
        public const int RequestByteCount_Maximum = 8192;
    }
}
