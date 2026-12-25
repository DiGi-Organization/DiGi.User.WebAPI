using DiGi.User.Classes;
using DiGi.User.PostgreSQL.Classes;
using DiGi.WebAPI.Classes;
using DiGi.WebAPI.Interfaces;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// Resolves personal access tokens against the <c>user_access_tokens</c> table, for the extensions that accept them on a route (<see cref="IAccessTokenValidator"/>).
    /// <para>Registered as a singleton by <see cref="Modify.InitializeAsync(Microsoft.Extensions.DependencyInjection.IServiceCollection)"/>. Every denial - no token, an unknown, revoked or expired one, one of another scope, or a database that cannot be reached - answers null, which the route turns into 401: the lookup fails closed.</para>
    /// </summary>
    public class UserAccessTokenValidator : IAccessTokenValidator
    {
        private readonly UserPostgreSQLConverter userPostgreSQLConverter;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAccessTokenValidator"/> class.
        /// </summary>
        /// <param name="userPostgreSQLConverter">The converter the tokens are read through.</param>
        public UserAccessTokenValidator(UserPostgreSQLConverter userPostgreSQLConverter)
        {
            this.userPostgreSQLConverter = userPostgreSQLConverter;
        }

        /// <inheritdoc/>
        public async Task<string?> EmailAsync(string? authorizationHeader, string scope, CancellationToken cancellationToken = default)
        {
            string? accessTokenString = Query.AccessTokenString(authorizationHeader);
            if (accessTokenString is null || string.IsNullOrWhiteSpace(scope))
            {
                return null;
            }

            string? tokenHash = Query.AccessTokenHash(accessTokenString);

            try
            {
                string? email = await userPostgreSQLConverter.GetUserAccessTokenEmailAsync(tokenHash, scope, cancellationToken: cancellationToken);
                if (email is null)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: personal access token refused for scope {Scope}", nameof(UserAccessTokenValidator), scope);
                }

                return email;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) when (exception is NpgsqlException or InvalidOperationException or TimeoutException)
            {
                Serilog.Modify.Log(exception, "{Type}: personal access token lookup failed", nameof(UserAccessTokenValidator));
                return null;
            }
        }

        /// <inheritdoc/>
        public async Task<AccessTokenIdentity?> IdentityAsync(string? authorizationHeader, IReadOnlyCollection<string> scopes, CancellationToken cancellationToken = default)
        {
            string? accessTokenString = Query.AccessTokenString(authorizationHeader);
            if (accessTokenString is null || scopes is null || scopes.Count == 0)
            {
                return null;
            }

            string? tokenHash = Query.AccessTokenHash(accessTokenString);

            try
            {
                (string Email, UserAccessToken UserAccessToken)? userAccessTokenOwner = await userPostgreSQLConverter.GetUserAccessTokenOwnerAsync(tokenHash, scopes, cancellationToken: cancellationToken);
                if (userAccessTokenOwner is not (string email, UserAccessToken userAccessToken) || userAccessToken.Scope is not string scope)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: personal access token refused for scopes {Scopes}", nameof(UserAccessTokenValidator), string.Join(", ", scopes));
                    return null;
                }

                return new AccessTokenIdentity(email, userAccessToken.Id, userAccessToken.Name, scope);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) when (exception is NpgsqlException or InvalidOperationException or TimeoutException)
            {
                Serilog.Modify.Log(exception, "{Type}: personal access token lookup failed", nameof(UserAccessTokenValidator));
                return null;
            }
        }
    }
}
