using DiGi.User.Classes;
using DiGi.User.PostgreSQL;
using DiGi.User.PostgreSQL.Classes;
using DiGi.WebAPI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.Classes
{
    /// <summary>
    /// Controller responsible for handling user-related operations, including authentication, session lifecycle and access to protected data.
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public partial class UserController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly DiGi.WebAPI.Classes.SecurityKeyManager securityKeyManager;

        private readonly DiGi.WebAPI.Classes.TokenRevocationStore tokenRevocationStore;

        private readonly UserPostgreSQLConverter userPostgreSQLConverter;

        private readonly SignInAttemptLimiter signInAttemptLimiter;

        private readonly DiGi.WebAPI.Classes.SessionValidityStore sessionValidityStore;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserController"/> class.
        /// <para>This is deliberately the only public constructor: a second one makes the controller ambiguous to the
        /// activator and every endpoint answers 500 at request time, with the build still green.</para>
        /// </summary>
        /// <param name="securityKeyManager">The security key manager used for managing cryptographic keys.</param>
        /// <param name="tokenRevocationStore">The token revocation store used for terminating sessions.</param>
        /// <param name="userPostgreSQLConverter">The converter used to read users and their credentials from PostgreSQL.</param>
        /// <param name="signInAttemptLimiter">The limiter counting failed sign-in attempts against the address each one came from.</param>
        /// <param name="sessionValidityStore">The store refusing the sessions a password change has ended; the password change drops what it remembers of the account.</param>
        public UserController(DiGi.WebAPI.Classes.SecurityKeyManager securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore tokenRevocationStore, UserPostgreSQLConverter userPostgreSQLConverter, SignInAttemptLimiter signInAttemptLimiter, DiGi.WebAPI.Classes.SessionValidityStore sessionValidityStore)
        {
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.userPostgreSQLConverter = userPostgreSQLConverter;
            this.signInAttemptLimiter = signInAttemptLimiter;
            this.sessionValidityStore = sessionValidityStore;
        }

        // This endpoint is protected
        /// <summary>
        /// Retrieves the stored record of the authenticated user.
        /// <para>The record is read for the email carried by the presented token, so a caller can only ever read itself.
        /// The credential columns are not part of the <see cref="User.Classes.User"/> payload and are never returned.</para>
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the stored user, a not found result, or an authorization error.</returns>
        [HttpGet("secure-data", Name = $"{nameof(UserController)}_{nameof(GetProtectedDataAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(typeof(User.Classes.User), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetProtectedDataAsync(CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(GetProtectedDataAsync));

            // Accessing the email from the token claims
            string userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(userEmail))
            {
                return Unauthorized();
            }

            if (userPostgreSQLConverter is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "No {Type} available", nameof(UserPostgreSQLConverter));
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            User.Classes.User? user = await userPostgreSQLConverter.GetUserByEmailAsync(userEmail, cancellationToken: cancellationToken);

            string? json = Core.Convert.ToSystem_String(user);
            if (string.IsNullOrWhiteSpace(json))
            {
                return NotFound();
            }

            return Content(json, "application/json");
        }

        /// <summary>
        /// Changes the settings of the authenticated user - today, their first and last name - and returns the stored record.
        /// <para>The user changed is the one whose email the presented token carries, so a caller can only ever change itself. Only the names are written (<see cref="UserPostgreSQLConverter.SetUserNamesAsync(string?, string?, string?, int, CancellationToken)"/>); the level and the credential cannot be reached from here.</para>
        /// <para>Each name is trimmed and a blank one is cleared. A name longer than <see cref="Constants.Default.UserNameMaxLength"/> characters, or holding a control character, is refused with 400 and nothing is written (<see cref="Query.TryGetUserName(string?, out string?)"/>).</para>
        /// </summary>
        /// <param name="userSettings">The new settings.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the stored user, a bad request, a not found result, or an authorization error.</returns>
        [HttpPost("settings", Name = $"{nameof(UserController)}_{nameof(SetSettingsAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(typeof(User.Classes.User), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SetSettingsAsync([FromBody] Classes.UserSettings? userSettings, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(SetSettingsAsync));

            string userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(userEmail))
            {
                return Unauthorized();
            }

            if (userSettings is null || !Query.TryGetUserName(userSettings.FirstName, out string? firstName) || !Query.TryGetUserName(userSettings.LastName, out string? lastName))
            {
                return BadRequest();
            }

            if (userPostgreSQLConverter is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "No {Type} available", nameof(UserPostgreSQLConverter));
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            if (!await userPostgreSQLConverter.SetUserNamesAsync(userEmail, firstName, lastName, cancellationToken: cancellationToken))
            {
                return NotFound();
            }

            User.Classes.User? user = await userPostgreSQLConverter.GetUserByEmailAsync(userEmail, cancellationToken: cancellationToken);

            string? json = Core.Convert.ToSystem_String(user);
            if (string.IsNullOrWhiteSpace(json))
            {
                return NotFound();
            }

            Serilog.Modify.Log("Settings changed for {Email}", userEmail);
            return Content(json, "application/json");
        }

        /// <summary>
        /// Lists the active personal access tokens of the authenticated user - not revoked, not expired - newest first. The secrets are never returned; they cannot be, as only their hashes are stored.
        /// <para>Session only: the route sits behind <c>[Authorize]</c>, which accepts the one-hour session JWT and never a personal access token, so a token cannot be used to manage tokens.</para>
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the token descriptions, or an authorization error, or 500 when they could not be read. A call with the subject header of an AI model answers 403 <c>NotForModels</c>.</returns>
        [HttpGet("accesstokens", Name = $"{nameof(UserController)}_{nameof(GetAccessTokensAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(typeof(List<UserAccessToken>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAccessTokensAsync(CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(GetAccessTokensAsync));

            string userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(userEmail))
            {
                return Unauthorized();
            }

            // Any value closes the route: a model never reads, creates or revokes a token.
            if (Request.Headers.ContainsKey(Constants.Session.SubjectHeaderName))
            {
                return Forbidden("NotForModels", "An AI model cannot do this.");
            }

            List<UserAccessToken>? userAccessTokens = await userPostgreSQLConverter.GetUserAccessTokensAsync(userEmail, cancellationToken: cancellationToken);
            if (userAccessTokens is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Access tokens could not be read");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            return Content(Core.Convert.ToSystem_String(userAccessTokens) ?? "[]", "application/json");
        }

        /// <summary>
        /// Creates a personal access token for the authenticated user: a long-lived, revocable credential limited to one scope - <see cref="DiGi.WebAPI.Constants.AccessTokenScope.OrtoAreaRead"/>, the default when the body omits it, <see cref="DiGi.WebAPI.Constants.AccessTokenScope.NodeRead"/> or <see cref="DiGi.WebAPI.Constants.AccessTokenScope.NodeRun"/> - for a script or an AI model to act as this user without the one-hour session.
        /// <para>The secret is returned once, in <c>Token</c>, and never again: only its SHA-256 hash is stored (<see cref="Query.AccessTokenHash(string?)"/>). Every token expires - after <see cref="Constants.AccessToken.LifetimeDays_Default"/> days unless the body asks for 1 to <see cref="Constants.AccessToken.LifetimeDays_Maximum"/>; a <see cref="DiGi.WebAPI.Constants.AccessTokenScope.NodeRun"/> token after, and for at most, <see cref="Constants.AccessToken.LifetimeDays_Maximum_NodeRun"/> days - and a user holds at most <see cref="Constants.AccessToken.ActiveTokenCount_Maximum"/> active tokens.</para>
        /// <para>Session only (<c>[Authorize]</c>): a personal access token can never create another.</para>
        /// </summary>
        /// <param name="userAccessTokenParameter">The name, lifetime and scope of the new token; a scope omitted or null gives <see cref="DiGi.WebAPI.Constants.AccessTokenScope.OrtoAreaRead"/>.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the secret and the token description; 400 for a missing or too long name, a lifetime out of range or an unknown scope; 409 when the user already holds the maximum; 401 without a session; 500 when the token could not be stored. A call with the subject header of an AI model answers 403 <c>NotForModels</c>.</returns>
        [HttpPost("accesstokens", Name = $"{nameof(UserController)}_{nameof(CreateAccessTokenAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateAccessTokenAsync([FromBody] UserAccessTokenParameter? userAccessTokenParameter, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(CreateAccessTokenAsync));

            string userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(userEmail))
            {
                return Unauthorized();
            }

            // Any value closes the route: a model never reads, creates or revokes a token.
            if (Request.Headers.ContainsKey(Constants.Session.SubjectHeaderName))
            {
                return Forbidden("NotForModels", "An AI model cannot do this.");
            }

            string? name = userAccessTokenParameter?.Name?.Trim();
            if (string.IsNullOrEmpty(name) || name.Length > Constants.AccessToken.NameMaxLength || name.Any(char.IsControl))
            {
                return BadRequest(new { Message = $"Give the token a name of 1 to {Constants.AccessToken.NameMaxLength} characters." });
            }

            string scope = userAccessTokenParameter?.Scope ?? DiGi.WebAPI.Constants.AccessTokenScope.OrtoAreaRead;
            if (scope is not (DiGi.WebAPI.Constants.AccessTokenScope.OrtoAreaRead or DiGi.WebAPI.Constants.AccessTokenScope.NodeRead or DiGi.WebAPI.Constants.AccessTokenScope.NodeRun))
            {
                return BadRequest(new { Message = "Unknown scope." });
            }

            int lifetimeDays_Maximum = scope == DiGi.WebAPI.Constants.AccessTokenScope.NodeRun ? Constants.AccessToken.LifetimeDays_Maximum_NodeRun : Constants.AccessToken.LifetimeDays_Maximum;

            int days = userAccessTokenParameter?.Days ?? Math.Min(Constants.AccessToken.LifetimeDays_Default, lifetimeDays_Maximum);
            if (days < 1 || days > lifetimeDays_Maximum)
            {
                return BadRequest(new { Message = $"The lifetime must be 1 to {lifetimeDays_Maximum} days." });
            }

            List<UserAccessToken>? userAccessTokens = await userPostgreSQLConverter.GetUserAccessTokensAsync(userEmail, cancellationToken: cancellationToken);
            if (userAccessTokens is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Access tokens could not be read");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            if (userAccessTokens.Count >= Constants.AccessToken.ActiveTokenCount_Maximum)
            {
                return Conflict(new { Message = $"At most {Constants.AccessToken.ActiveTokenCount_Maximum} active tokens; revoke one first." });
            }

            DateTimeOffset createdAt = DateTimeOffset.UtcNow;
            UserAccessToken userAccessToken = new(Guid.NewGuid(), name, scope, createdAt, createdAt.AddDays(days), null);

            string accessTokenString = Create.UserAccessTokenString();

            // The insert re-checks the limit in the same statement, so a false here after the count above is a concurrent
            // create (or a user row that disappeared), not a database failure.
            if (!await userPostgreSQLConverter.InsertUserAccessTokenAsync(userEmail, userAccessToken, Query.AccessTokenHash(accessTokenString), Constants.AccessToken.ActiveTokenCount_Maximum, cancellationToken: cancellationToken))
            {
                return Conflict(new { Message = $"At most {Constants.AccessToken.ActiveTokenCount_Maximum} active tokens; revoke one first." });
            }

            Serilog.Modify.Log("Access token {Id} created for {Email}, scope {Scope}, {Days} day(s)", userAccessToken.Id, userEmail, scope, days);

            JsonObject jsonObject = new()
            {
                ["Token"] = accessTokenString,
                ["AccessToken"] = JsonNode.Parse(Core.Convert.ToSystem_String(userAccessToken) ?? "{}")
            };

            return Content(jsonObject.ToJsonString(), "application/json");
        }

        /// <summary>
        /// Revokes one personal access token of the authenticated user; every later request carrying it is refused. A token of another user is never matched, so it answers 404 like an unknown one.
        /// <para>Session only (<c>[Authorize]</c>).</para>
        /// </summary>
        /// <param name="id">The identifier of the token.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/>: 200 when the token was revoked, 400 without an identifier, 404 when no active token of this user has it, 401 without a session. A call with the subject header of an AI model answers 403 <c>NotForModels</c>.</returns>
        [HttpDelete("accesstokens", Name = $"{nameof(UserController)}_{nameof(RevokeAccessTokenAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RevokeAccessTokenAsync([FromQuery(Name = "id")] Guid? id, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(RevokeAccessTokenAsync));

            string userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(userEmail))
            {
                return Unauthorized();
            }

            // Any value closes the route: a model never reads, creates or revokes a token.
            if (Request.Headers.ContainsKey(Constants.Session.SubjectHeaderName))
            {
                return Forbidden("NotForModels", "An AI model cannot do this.");
            }

            // Nullable binding on purpose: an absent or unreadable id must be refused rather than read as Guid.Empty.
            if (id is not Guid id_Value || id_Value == Guid.Empty)
            {
                return BadRequest();
            }

            if (!await userPostgreSQLConverter.RevokeUserAccessTokenAsync(userEmail, id_Value, cancellationToken: cancellationToken))
            {
                return NotFound();
            }

            Serilog.Modify.Log("Access token {Id} revoked by {Email}", id_Value, userEmail);
            return Ok(new { Message = "Token revoked." });
        }

        /// <summary>
        /// Says which AI models the DiGi assistants may answer the authenticated user with. The operator sets it per account in the GIS tray; it is Off until then.
        /// <para>A caller that gets no 200 answer has to treat the account as Off.</para>
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing <c>AssistantAccess</c> as the number of <see cref="User.Enums.AssistantAccess"/>, or an authorization error.</returns>
        [HttpGet("assistantaccess", Name = $"{nameof(UserController)}_{nameof(GetAssistantAccessAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAssistantAccessAsync(CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(GetAssistantAccessAsync));

            string userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(userEmail))
            {
                return Unauthorized();
            }

            int assistantAccess = (int)await userPostgreSQLConverter.GetAssistantAccessAsync(userEmail, cancellationToken: cancellationToken);
            return Content(new JsonObject { ["AssistantAccess"] = assistantAccess }.ToJsonString(), "application/json");
        }

        /// <summary>
        /// Says whether the authenticated account may write shared data. The operator switches it on per account in the GIS tray; it is off until then.
        /// <para>The value is read from the database at the moment of asking, with no cache, so a switch-off shows in the very next answer.</para>
        /// <para>A missing account, a missing column or a database error answers false, and a caller that gets no 200 answer has to treat the account as unable to write.</para>
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing <c>SharedDataWriter</c> as a boolean, or an authorization error.</returns>
        [HttpGet("shareddatawriter", Name = $"{nameof(UserController)}_{nameof(GetSharedDataWriterAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSharedDataWriterAsync(CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(GetSharedDataWriterAsync));

            string userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(userEmail))
            {
                return Unauthorized();
            }

            // The fail-closed rule lives in the read itself, so this route adds no second reading of the value:
            // a missing account, a missing column and a database error each reach it as false.
            bool sharedDataWriter = await userPostgreSQLConverter.GetSharedDataWriterAsync(userEmail, cancellationToken: cancellationToken);
            return Content(new JsonObject { ["SharedDataWriter"] = sharedDataWriter }.ToJsonString(), "application/json");
        }

        // This endpoint generates the token based on Email
        /// <summary>
        /// Authenticates a user against the credential stored in PostgreSQL and generates a JWT security token carrying a
        /// fresh session identifier (jti claim).
        /// <para>Every outcome that is not an exact password match answers 401, and all of them take the same time: an
        /// unknown email, an account whose credential was never set, and a wrong password are indistinguishable to the
        /// caller. The server log distinguishes them.</para>
        /// <para>Failures are counted against the address the request arrives from, with two limits in
        /// <see cref="Constants.SignIn.Window"/> (<see cref="Constants.SignIn.FailuresPerAccountAndAddress"/> for an
        /// account and an address together, <see cref="Constants.SignIn.FailuresPerAddress"/> for an address): the
        /// failure that reaches a limit answers <c>429</c> with a <c>Retry-After</c> naming when the oldest counted
        /// failure ages out, and the answer is the same for an account that exists and one that does not, because
        /// both count. <b>A correct password is accepted whatever the counters say</b> - the limit slows guessing
        /// and never keeps the owner of an account out of it - so only failures are counted, and no account is ever
        /// locked: a window that has passed counts nothing. The address is the one the request arrives from;
        /// <c>CF-Connecting-IP</c> is read only from the deployment's own proxy and
        /// <see cref="DiGi.WebAPI.Constants.ClientAddress.HeaderName"/> only from its own relays (see
        /// <see cref="SignInAttemptLimiter.ClientAddress"/>, which is the shared rule of
        /// <see cref="DiGi.WebAPI.Query.ClientAddress"/>), so a caller cannot choose which counter it is
        /// counted against by sending a header.</para>
        /// </summary>
        /// <param name="userLogin">The login credentials of the user.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the generated token upon success; an unauthorized result for a credential that does not match; 429 with a <c>Retry-After</c> header when this address has reached a limit of failures.</returns>
        [HttpPost("login", Name = $"{nameof(UserController)}_{nameof(LoginAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LoginAsync([FromBody] UserLogin userLogin, CancellationToken cancellationToken = default)
        {
            // The submitted password must never reach the log, so only the email is ever recorded.
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(LoginAsync));

            if (userLogin is null || string.IsNullOrWhiteSpace(userLogin.Email) || string.IsNullOrWhiteSpace(userLogin.Password))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Login rejected: incomplete credentials");
                return Unauthorized();
            }

            if (userPostgreSQLConverter is null)
            {
                // A server fault rather than a bad credential, so it is not reported as one.
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "No {Type} available", nameof(UserPostgreSQLConverter));
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            // A missing user, a user with no credential and a wrong password all land here, and IsPasswordValid spends
            // the same work on each, so the three are indistinguishable to the caller. They are logged apart.
            UserCredential? userCredential = await userPostgreSQLConverter.GetUserCredentialAsync(userLogin.Email, cancellationToken: cancellationToken);
            if (!userCredential.IsPasswordValid(userLogin.Password))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, userCredential is null ? "Login rejected: no stored credential for {Email}" : "Login rejected: password mismatch for {Email}", userLogin.Email);
                return PasswordFailure(userLogin.Email);
            }

            string? tokenString = securityKeyManager.TokenString(userLogin.Email, DateTimeOffset.UtcNow);
            if (tokenString is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "Token could not be issued for {Email}", userLogin.Email);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            Serilog.Modify.Log("Login accepted for {Email}", userLogin.Email);
            return Ok(new { Token = tokenString });
        }

        /// <summary>
        /// Introspects the current session, returning the identity and token metadata of the presented token, and in <c>AuthTime</c> when the user last signed in with their password (null for a token issued before this was recorded).
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> containing the session information, or an authorization error.</returns>
        [HttpGet("session", Name = $"{nameof(UserController)}_{nameof(GetSession)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult GetSession()
        {
            JwtSecurityToken? jwtSecurityToken = ReadPresentedToken();
            if (jwtSecurityToken is null)
            {
                return Unauthorized();
            }

            return Ok(new
            {
                Email = User.FindFirst(ClaimTypes.Email)?.Value,
                Jti = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value,
                IssuedAt = new DateTimeOffset(jwtSecurityToken.IssuedAt, TimeSpan.Zero),
                ExpiresAt = new DateTimeOffset(jwtSecurityToken.ValidTo, TimeSpan.Zero),
                AuthTime = User.AuthenticatedAt()
            });
        }

        /// <summary>
        /// Issues a new token for the identity of the presented token, starting an independent session; the presented token remains valid until its own expiration.
        /// <para>The time of the last sign-in with a password is copied unchanged, so refreshing never makes a session fresh.</para>
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> containing the new token, or an authorization error.</returns>
        [HttpPost("session/refresh", Name = $"{nameof(UserController)}_{nameof(Refresh)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Refresh()
        {
            string? email = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrWhiteSpace(email))
            {
                return Unauthorized();
            }

            // The time of the password, not of this refresh: a token without it stays without it.
            string? tokenString = securityKeyManager.TokenString(email, User.AuthenticatedAt());
            if (tokenString is null)
            {
                return StatusCode(500);
            }

            return Ok(new { Token = tokenString });
        }

        /// <summary>
        /// Terminates the current session by revoking the presented token until its natural expiration; every subsequent request carrying it is rejected.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> confirming the revocation, a bad request when the token cannot be revoked, or an authorization error.</returns>
        [HttpPost("logout", Name = $"{nameof(UserController)}_{nameof(Logout)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult Logout()
        {
            string? jti = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            if (string.IsNullOrWhiteSpace(jti))
            {
                return BadRequest(new { Message = "This token does not carry a session identifier (jti) and cannot be revoked. Please log in again to receive a new token." });
            }

            JwtSecurityToken? jwtSecurityToken = ReadPresentedToken();
            if (jwtSecurityToken is null)
            {
                return Unauthorized();
            }

            tokenRevocationStore.Revoke(jti, new DateTimeOffset(jwtSecurityToken.ValidTo, TimeSpan.Zero));

            return Ok(new { Message = "Session terminated. The presented token is revoked until its expiration." });
        }

        /// <summary>
        /// Counts a password that did not match and answers it: 401, or 429 with <c>Retry-After</c> when the failure reaches a limit.
        /// <para>Failures are counted here, and only here: a correct password is accepted whatever the counters say, so a limit can only ever be reached through failures - which is what stops one caller's failures from keeping the owner of the account out of it. An unknown account counts the same, so the 429 does not tell the two apart either.</para>
        /// </summary>
        /// <param name="email">The email of the account the password was presented for.</param>
        /// <returns>The refusal.</returns>
        private IActionResult PasswordFailure(string email)
        {
            TimeSpan? retryAfter = signInAttemptLimiter.RecordFailure(signInAttemptLimiter.ClientAddress(HttpContext), email);
            if (retryAfter is null)
            {
                return Unauthorized();
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Password refused: too many failed attempts for {Email}", email);
            Response.Headers["Retry-After"] = ((int)Math.Max(1, Math.Ceiling(retryAfter.Value.TotalSeconds))).ToString(System.Globalization.CultureInfo.InvariantCulture);
            return StatusCode(StatusCodes.Status429TooManyRequests);
        }

        /// <summary>
        /// Reads the bearer token from the Authorization header, already validated by the authentication middleware for any authorized action.
        /// </summary>
        /// <returns>The presented <see cref="JwtSecurityToken"/>, or null when the header does not carry a bearer token.</returns>
        private JwtSecurityToken? ReadPresentedToken()
        {
            string? authorizationHeader = Request.Headers.Authorization;
            if (authorizationHeader is null || !authorizationHeader.StartsWith("Bearer ", StringComparison.Ordinal))
            {
                return null;
            }

            JwtSecurityTokenHandler tokenHandler = new();
            return tokenHandler.ReadJwtToken(authorizationHeader["Bearer ".Length..]);
        }
    }
}