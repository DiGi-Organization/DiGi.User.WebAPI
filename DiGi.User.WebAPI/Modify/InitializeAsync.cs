using DiGi.User.PostgreSQL.Classes;
using DiGi.WebAPI;
using DiGi.WebAPI.Classes;
using DiGi.WebAPI.Enums;
using DiGi.WebAPI.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Initializes the authentication and authorization services for the Web API, including security key management,
        /// token revocation, the check of ended sessions and the PostgreSQL converters the controllers read users from.
        /// <para>A session token is accepted only when it has not been revoked and the account's sessions have not been
        /// ended since its user signed in (<c>users.sessions_valid_from</c>, read through
        /// <see cref="SessionValidityStore"/>). When that moment cannot be read the request answers 503, not 401, which
        /// the web pages would take as a spent session.</para>
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> to add services to.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public static async Task InitializeAsync(this IServiceCollection serviceCollection)
        {
            if (serviceCollection is null)
            {
                return;
            }

            DiGi.WebAPI.Classes.SecurityKeyManager securityKeyManager = new();
            securityKeyManager.Generate();

            serviceCollection.AddSingleton(securityKeyManager);

            DiGi.WebAPI.Classes.TokenRevocationStore tokenRevocationStore = new();
            serviceCollection.AddSingleton(tokenRevocationStore);

            // Ends sessions by a password change. Registered once for the whole service host: the other extensions
            // resolve the same store (DiGi-Organization/DiGi.GIS.WebAPI#113).
            serviceCollection.TryAddSingleton<ISessionsValidFromProvider>(serviceProvider => new Classes.UserSessionsValidFromProvider(serviceProvider.GetRequiredService<UserPostgreSQLConverter>()));
            serviceCollection.TryAddSingleton(serviceProvider => new SessionValidityStore(serviceProvider.GetRequiredService<ISessionsValidFromProvider>(), serviceProvider.GetService<TimeProvider>()));

            // The limiter of sign-in attempts (21 §6). Whose forwarded client address is accepted is a setting of
            // the deployment - it names the deployment's own proxy and relays - so it comes from the environment
            // rather than from a committed file, and with nothing set no header is trusted at all. The first
            // registration wins, so every extension in the service host shares one ClientAddressOptions
            // (DiGi-Organization/DiGi.WebAPI#9); the limiter resolves the registered one, so an extension that
            // registers it first is the one everybody uses.
            serviceCollection.TryAddSingleton(DiGi.WebAPI.Create.ClientAddressOptions());
            serviceCollection.AddSingleton(serviceProvider => new Classes.SignInAttemptLimiter(serviceProvider.GetRequiredService<DiGi.WebAPI.Classes.ClientAddressOptions>()));

            serviceCollection.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async tokenValidatedContext =>
                    {
                        ClaimsPrincipal? claimsPrincipal = tokenValidatedContext.Principal;

                        string? jti = claimsPrincipal?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
                        if (tokenRevocationStore.IsRevoked(jti))
                        {
                            tokenValidatedContext.Fail("Token has been revoked.");
                            return;
                        }

                        // The time of the password rather than of the token: a refresh writes a new issue time, so a
                        // session signed in before a password change would otherwise survive by being refreshed.
                        SessionValidityStore sessionValidityStore = tokenValidatedContext.HttpContext.RequestServices.GetRequiredService<SessionValidityStore>();
                        SessionValidity sessionValidity = await sessionValidityStore.SessionValidityAsync(claimsPrincipal?.FindFirst(ClaimTypes.Email)?.Value, claimsPrincipal.AuthenticatedAt() ?? claimsPrincipal.IssuedAt(), tokenValidatedContext.HttpContext.RequestAborted);
                        if (sessionValidity == SessionValidity.Valid)
                        {
                            return;
                        }

                        if (sessionValidity == SessionValidity.Unavailable)
                        {
                            tokenValidatedContext.HttpContext.Items[Constants.Session.UnavailableItemKey] = true;
                        }

                        tokenValidatedContext.Fail("The session has ended or cannot be checked.");
                    },
                    OnChallenge = jwtBearerChallengeContext =>
                    {
                        if (jwtBearerChallengeContext.HttpContext.Items.ContainsKey(Constants.Session.UnavailableItemKey))
                        {
                            jwtBearerChallengeContext.HandleResponse();
                            jwtBearerChallengeContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                        }

                        return Task.CompletedTask;
                    }
                };

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,

                    IssuerSigningKeyResolver = (token, securityToken, kid, parameters) =>
                    {
                        List<SymmetricSecurityKey> symmetricSecurityKeys = [];
                        foreach (DiGi.WebAPI.Classes.SecurityKey securityKey in securityKeyManager.SecurityKeys)
                        {
                            symmetricSecurityKeys.Add(new SymmetricSecurityKey(securityKey.GetBytes()));
                        }

                        return symmetricSecurityKeys;
                    }
                };
            });

            serviceCollection.AddAuthorization();

            // Converters are registered by concrete type so a controller can inject UserPostgreSQLConverter directly,
            // matching DiGi.GIS.WebAPI.Modify.InitializeAsync. The configuration is read beside this extension, never
            // beside DiGi.User.PostgreSQL.dll: the service host loads every extension into one load context, so that
            // shared assembly comes from the first extension folder that ships it - extensions\gis since
            // DiGi-Organization/DiGi.GIS.WebAPI#114 - and no login worked (DiGi-Organization/DiGi.User.WebAPI#12).
            string? directory_Extension = Path.GetDirectoryName(typeof(Modify).Assembly.Location);
            UserPostgreSQLConverterManager? userPostgreSQLConverterManager = PostgreSQL.Create.UserPostgreSQLConverterManager(directory_Extension);

            List<PostgreSQL.Interfaces.IUserPostgreSQLConverter>? userPostgreSQLConverters = userPostgreSQLConverterManager?.GetPostgreSQLConverters<PostgreSQL.Interfaces.IUserPostgreSQLConverter>();
            if (userPostgreSQLConverters is not null)
            {
                foreach (PostgreSQL.Interfaces.IUserPostgreSQLConverter userPostgreSQLConverter in userPostgreSQLConverters)
                {
                    serviceCollection.AddSingleton(userPostgreSQLConverter.GetType(), userPostgreSQLConverter);
                }
            }

            // UserController takes a UserPostgreSQLConverter, and a controller is activated per request: without a
            // registration, activation throws and EVERY endpoint answers 500. A converter with no connection data
            // makes login deny by default, because its own guards return null before a connection is ever opened, and
            // every signed-in request answer 503, because an ended session cannot be told from a live one.
            if (userPostgreSQLConverters is null || userPostgreSQLConverters.Count == 0)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "No {Type} configured. Place {FileName} in {Directory}. Login denies every request until it is present.", nameof(UserPostgreSQLConverter), PostgreSQL.Constants.FileName.PostgreSQL_Main, directory_Extension ?? string.Empty);
                serviceCollection.AddSingleton(new UserPostgreSQLConverter(null));
            }

            // Personal access tokens are opaque, not JWTs, so the bearer pipeline above never accepts one; only the routes
            // of other extensions that take this validator do, for the scope they name. A converter without connection
            // data makes every lookup answer null, so the tokens deny by default like login does.
            serviceCollection.AddSingleton<DiGi.WebAPI.Interfaces.IAccessTokenValidator>(serviceProvider => new Classes.UserAccessTokenValidator(serviceProvider.GetRequiredService<UserPostgreSQLConverter>()));

            // DiGi.Node reads accounts only through this directory. Without it every node route of a user
            // answers 503.
            serviceCollection.AddSingleton<DiGi.Node.Interfaces.IUserDirectory>(serviceProvider => new Classes.UserDirectory(serviceProvider.GetRequiredService<UserPostgreSQLConverter>()));
        }
    }
}