namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// The encrypted API key inside a <see cref="UserModelParameter"/>.
    /// </summary>
    public class UserModelKeyParameter
    {
        /// <summary>
        /// Gets or sets the AES-256-GCM ciphertext followed by its 16-byte tag, as Base64.
        /// </summary>
        public string? Encrypted { get; set; }

        /// <summary>
        /// Gets or sets the 12-byte nonce, as Base64.
        /// </summary>
        public string? Nonce { get; set; }

        /// <summary>
        /// Gets or sets the number of the web server's secret the key was encrypted with, from 1.
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// Gets or sets the last characters of the key, at most <see cref="Constants.UserModel.KeyHintMaxLength"/>, by which the user recognises it.
        /// </summary>
        public string? Hint { get; set; }
    }
}
