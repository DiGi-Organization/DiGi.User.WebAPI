using DiGi.User.PostgreSQL.Classes;
using DiGi.WebAPI.Interfaces;
using Npgsql;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// Reads <c>users.sessions_valid_from</c> for <see cref="DiGi.WebAPI.Classes.SessionValidityStore"/>, which refuses the sessions a password change has ended.
    /// <para>Registered as a singleton by <see cref="Modify.InitializeAsync(Microsoft.Extensions.DependencyInjection.IServiceCollection)"/>. A value that cannot be read throws, so that the store denies: null would let every session of the account through.</para>
    /// </summary>
    public class UserSessionsValidFromProvider : ISessionsValidFromProvider
    {
        private readonly UserPostgreSQLConverter userPostgreSQLConverter;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserSessionsValidFromProvider"/> class.
        /// </summary>
        /// <param name="userPostgreSQLConverter">The converter whose connection data addresses the user database.</param>
        public UserSessionsValidFromProvider(UserPostgreSQLConverter userPostgreSQLConverter)
        {
            this.userPostgreSQLConverter = userPostgreSQLConverter;
        }

        /// <summary>
        /// Reads from when the sessions of one account are valid.
        /// <para>A database whose users table does not have the column yet answers null: only a write adds the column, a password change among them, so no moment has been stored there. Without this every signed-in request would be refused between a deployment and the first write.</para>
        /// </summary>
        /// <param name="email">The e-mail of the account.</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The moment a session of the account must not be older than, or null when no moment ends them.</returns>
        /// <exception cref="InvalidOperationException">There is no connection data for the user database.</exception>
        /// <exception cref="NpgsqlException">The value could not be read from the database.</exception>
        public async Task<DateTimeOffset?> SessionsValidFromAsync(string email, CancellationToken cancellationToken = default)
        {
            // The converter's own read answers null without a connection, which here would mean "no session is ended".
            await using NpgsqlConnection npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(userPostgreSQLConverter.ConnectionData)
                ?? throw new InvalidOperationException("No connection data for the user database: the sessions cannot be checked.");

            await npgsqlConnection.OpenAsync(cancellationToken);

            try
            {
                return await UserPostgreSQLConverter.GetSessionsValidFromAsync(npgsqlConnection, email, cancellationToken: cancellationToken);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedColumn)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the users table has no sessions_valid_from column yet; no session is ended", nameof(UserSessionsValidFromProvider));
                return null;
            }
        }
    }
}
