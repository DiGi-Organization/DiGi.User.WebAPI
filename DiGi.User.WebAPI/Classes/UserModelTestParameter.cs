using DiGi.User.Enums;

namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// The body of <c>POST user/models/{id}/test</c>: the outcome of a test the web server made.
    /// </summary>
    public class UserModelTestParameter
    {
        /// <summary>
        /// Gets or sets the outcome. Required.
        /// </summary>
        public UserModelTestResult? TestResult { get; set; }
    }
}
