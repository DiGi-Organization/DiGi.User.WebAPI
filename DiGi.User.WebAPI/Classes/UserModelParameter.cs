using DiGi.User.Enums;
using System;

namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// The body of <c>POST user/models</c> and <c>POST user/models/{id}/update</c>: an AI model the signed-in user connects or changes.
    /// <para>The web server sends it, after it encrypted the key. The key itself never reaches this service.</para>
    /// </summary>
    public class UserModelParameter
    {
        /// <summary>
        /// Gets or sets the identifier of a new connection. The web server chooses it, because the encrypted key is bound to it. Ignored by an update, which reads it from the path.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// Gets or sets where the model runs. Ignored by an update: it never changes.
        /// </summary>
        public UserModelKind Kind { get; set; }

        /// <summary>
        /// Gets or sets the name the user gives the connection, unique within the account. Required.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the name of the cloud service; null for a model on the user's own computer. Ignored by an update: the encrypted key is bound to it.
        /// </summary>
        public string? Provider { get; set; }

        /// <summary>
        /// Gets or sets the model, as the service or the local program names it. Required.
        /// </summary>
        public string? Model { get; set; }

        /// <summary>
        /// Gets or sets the encrypted key. Required for a new cloud connection; null in an update keeps the stored key.
        /// </summary>
        public UserModelKeyParameter? Key { get; set; }

        /// <summary>
        /// Gets or sets the machine the model runs on; null for a cloud service. Ignored by an update.
        /// </summary>
        public Guid? NodeId { get; set; }
    }
}
