using DiGi.User.WebAPI.Classes;
using System.Linq;

namespace DiGi.User.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the stored form of an encrypted key, when it has the shape the web server's encryption produces.
        /// <para>Only the shape can be checked here: this service has no secret to open the key with.</para>
        /// </summary>
        /// <param name="userModelKeyParameter">The submitted key.</param>
        /// <returns>The key, or null when a part is missing, not Base64, or of the wrong size, or the hint shows more than the last characters.</returns>
        public static User.Classes.UserModelKey? UserModelKey(this UserModelKeyParameter? userModelKeyParameter)
        {
            if (userModelKeyParameter?.Encrypted is not string encrypted || userModelKeyParameter.Nonce is not string nonce || userModelKeyParameter.Version is < 1 or > short.MaxValue)
            {
                return null;
            }

            if (userModelKeyParameter.Hint is not string hint || string.IsNullOrWhiteSpace(hint) || hint.Length > Constants.UserModel.KeyHintMaxLength || hint.Any(char.IsControl))
            {
                return null;
            }

            byte[] bytes_Nonce = new byte[Constants.UserModel.KeyNonceByteCount];
            if (!System.Convert.TryFromBase64String(nonce, bytes_Nonce, out int count_Nonce) || count_Nonce != Constants.UserModel.KeyNonceByteCount)
            {
                return null;
            }

            byte[] bytes_Encrypted = new byte[Constants.UserModel.KeyEncryptedByteCount_Maximum];
            if (!System.Convert.TryFromBase64String(encrypted, bytes_Encrypted, out int count_Encrypted) || count_Encrypted <= Constants.UserModel.KeyTagByteCount)
            {
                return null;
            }

            return new User.Classes.UserModelKey(encrypted, nonce, userModelKeyParameter.Version);
        }
    }
}
