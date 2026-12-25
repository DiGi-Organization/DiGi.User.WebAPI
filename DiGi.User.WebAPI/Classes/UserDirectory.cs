using DiGi.Node.Classes;
using DiGi.Node.Interfaces;
using DiGi.User.PostgreSQL.Classes;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// Reads accounts for DiGi.Node from the user database (<see cref="IUserDirectory"/>), so that DiGi.Node never holds the connection to it.
    /// <para>Registered as a singleton by <see cref="Modify.InitializeAsync(Microsoft.Extensions.DependencyInjection.IServiceCollection)"/>. It keeps no cache, and nothing caches its answers: every check reads the user database. A database error is logged and answered as a read that failed, never as an account that does not exist.</para>
    /// </summary>
    public class UserDirectory : IUserDirectory
    {
        private readonly UserPostgreSQLConverter userPostgreSQLConverter;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDirectory"/> class.
        /// </summary>
        /// <param name="userPostgreSQLConverter">The converter the accounts are read through.</param>
        public UserDirectory(UserPostgreSQLConverter userPostgreSQLConverter)
        {
            this.userPostgreSQLConverter = userPostgreSQLConverter;
        }

        /// <inheritdoc/>
        public async Task<NodeUserResult?> TryGetUserAsync(string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            // A converter with no configuration reads nothing, which says nothing about the account.
            if (userPostgreSQLConverter.ConnectionData is null)
            {
                return null;
            }

            try
            {
                int? userId = await userPostgreSQLConverter.GetUserIdByEmailAsync(email, commandTimeout, cancellationToken);
                return new NodeUserResult(userId is null ? null : new NodeUser(userId.Value, email));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) when (exception is NpgsqlException or InvalidOperationException or TimeoutException)
            {
                Serilog.Modify.Log(exception, "{Type}: the account could not be read by its email", nameof(UserDirectory));
                return null;
            }
        }

        /// <inheritdoc/>
        public async Task<NodeUserResult?> TryGetUserAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (userPostgreSQLConverter.ConnectionData is null)
            {
                return null;
            }

            try
            {
                User.Classes.User? user = await userPostgreSQLConverter.GetUserByIdAsync(userId, commandTimeout, cancellationToken);
                return new NodeUserResult(user is null ? null : new NodeUser(userId, user.Email));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) when (exception is NpgsqlException or InvalidOperationException or TimeoutException)
            {
                Serilog.Modify.Log(exception, "{Type}: the account {UserId} could not be read", nameof(UserDirectory), userId);
                return null;
            }
        }

        /// <inheritdoc/>
        public async Task<List<int>?> ExistingUserIdsAsync(IEnumerable<int>? userIds, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            try
            {
                return await userPostgreSQLConverter.GetExistingUserIdsAsync(userIds, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) when (exception is NpgsqlException or InvalidOperationException or TimeoutException)
            {
                Serilog.Modify.Log(exception, "{Type}: the existing accounts could not be read", nameof(UserDirectory));
                return null;
            }
        }

        /// <inheritdoc/>
        public async Task<bool> IsSharedDataWriterAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            try
            {
                return await userPostgreSQLConverter.GetSharedDataWriterAsync(userId, commandTimeout, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) when (exception is NpgsqlException or InvalidOperationException or TimeoutException)
            {
                Serilog.Modify.Log(exception, "{Type}: the shared data switch of the account {UserId} could not be read", nameof(UserDirectory), userId);
                return false;
            }
        }

        /// <inheritdoc/>
        public async Task<List<NodeAccessToken>?> NodeAccessTokensAsync(int? userId = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (userPostgreSQLConverter.ConnectionData is null)
            {
                return null;
            }

            try
            {
                List<(int UserId, string Email, DiGi.User.Classes.UserAccessToken UserAccessToken)>? values = await userPostgreSQLConverter.GetUserAccessTokensByScopesAsync([DiGi.WebAPI.Constants.AccessTokenScope.NodeRead, DiGi.WebAPI.Constants.AccessTokenScope.NodeRun], userId, commandTimeout, cancellationToken);

                return values is null ? null : [.. values.Select(x => new NodeAccessToken(x.UserAccessToken.Id, x.UserId, x.Email, x.UserAccessToken.Name, x.UserAccessToken.Scope, x.UserAccessToken.CreatedAt))];
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) when (exception is NpgsqlException or InvalidOperationException or TimeoutException)
            {
                Serilog.Modify.Log(exception, "{Type}: the access tokens could not be read", nameof(UserDirectory));
                return null;
            }
        }
    }
}
