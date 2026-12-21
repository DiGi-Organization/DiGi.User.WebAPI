using DiGi.User.Enums;
using System;

namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// The body of <c>POST user/models/{id}/status</c>: what the web server learned about a connection - the result of a test, the time of the last use, and the same key encrypted again with a newer secret. Every part is optional, and nothing outside these three changes.
    /// <para>The web server sends it. The key itself never reaches this service, and no answer of the route carries it back.</para>
    /// </summary>
    public class UserModelStatusParameter
    {
        /// <summary>
        /// Gets or sets the outcome of a test the web server made; null leaves the stored outcome alone.
        /// </summary>
        public UserModelTestResult? TestResult { get; set; }

        /// <summary>
        /// Gets or sets the time of the last use of the connection; null leaves the stored time alone.
        /// </summary>
        public DateTimeOffset? Used { get; set; }

        /// <summary>
        /// Gets or sets the key encrypted again with a newer secret; null keeps the stored key. A version that is not higher than the stored one refuses the whole call.
        /// </summary>
        public UserModelKeyParameter? Key { get; set; }
    }
}
