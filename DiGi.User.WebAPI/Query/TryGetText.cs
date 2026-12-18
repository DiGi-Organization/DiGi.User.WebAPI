using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace DiGi.User.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Trims a required one-line text and says whether it can be stored: it must not be blank, longer than the limit, or hold a control character.
        /// </summary>
        /// <param name="value">The submitted text.</param>
        /// <param name="maxLength">The most characters after trimming.</param>
        /// <param name="text">The trimmed text, or null when it is refused.</param>
        /// <returns>True when the text can be stored; otherwise, false.</returns>
        public static bool TryGetText(string? value, int maxLength, [NotNullWhen(true)] out string? text)
        {
            text = value?.Trim();
            if (string.IsNullOrEmpty(text) || text.Length > maxLength || text.Any(char.IsControl))
            {
                text = null;
                return false;
            }

            return true;
        }
    }
}
