using System.Linq;

namespace DiGi.User.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Normalizes a submitted first or last name and says whether it can be stored.
        /// <para>The value is trimmed, and a blank one becomes null (the name is cleared). It is refused when it is longer than <see cref="Constants.Default.UserNameMaxLength"/> after trimming, or holds a control character - a line break or a tab in a name would break every page and file that shows it on one line.</para>
        /// </summary>
        /// <param name="value">The submitted name. This value can be null.</param>
        /// <param name="userName">The name to store: trimmed, or null to clear it. Null when the value is refused.</param>
        /// <returns>True when the value can be stored; false when it is refused.</returns>
        public static bool TryGetUserName(string? value, out string? userName)
        {
            userName = null;

            string? trimmed = value?.Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                return true;
            }

            if (trimmed.Length > Constants.Default.UserNameMaxLength || trimmed.Any(char.IsControl))
            {
                return false;
            }

            userName = trimmed;
            return true;
        }
    }
}
