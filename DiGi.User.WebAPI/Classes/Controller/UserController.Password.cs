using DiGi.User.Classes;
using DiGi.User.PostgreSQL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.Classes
{
    public partial class UserController
    {
        /// <summary>
        /// Changes the password of the authenticated user, ends every other session of the account and answers a new token for the calling one.
        /// <para>The account is the one whose email the presented token carries. A current password that does not match is refused exactly like a wrong password at <c>user/login</c>: the same 401, the same work, and it counts against the same limits (429). The new password must pass <see cref="PostgreSQL.Query.IsPasswordAcceptable(string?, string?)"/>, otherwise the answer is 400. Nothing is stored for either refusal.</para>
        /// <para>The password, <c>users.sessions_valid_from</c> and the end of the personal access tokens - unless <see cref="UserPasswordParameter.EndAccessTokens"/> is false - are written in one transaction. Every token signed in before that moment is then refused, the presented one included, and cannot be refreshed. The answered token counts as signed in at the moment of the change, because the current password has just been proven.</para>
        /// </summary>
        /// <param name="userPasswordParameter">The current password, the new one and the choice about the personal access tokens.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the new token; 400 for a missing body or a refused new password; 401 without a session or for a wrong current password; 404 when the account is gone; 429 with a <c>Retry-After</c> header when a limit of failures is reached; 500 when the token cannot be issued; 503 when the presented session cannot be checked.</returns>
        [HttpPost("password/change", Name = $"{nameof(UserController)}_{nameof(ChangePasswordAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> ChangePasswordAsync([FromBody] UserPasswordParameter? userPasswordParameter, CancellationToken cancellationToken = default)
        {
            // Neither password ever reaches the log.
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(ChangePasswordAsync));

            string userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(userEmail))
            {
                return Unauthorized();
            }

            if (userPasswordParameter is null)
            {
                return BadRequest();
            }

            // The current password is checked first, so that nothing is told about a new one to a caller who does not know it.
            UserCredential? userCredential = await userPostgreSQLConverter.GetUserCredentialAsync(userEmail, cancellationToken: cancellationToken);
            if (!userCredential.IsPasswordValid(userPasswordParameter.CurrentPassword))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "Password change refused: the current password of {Email} does not match", userEmail);
                return PasswordFailure(userEmail);
            }

            if (!DiGi.User.PostgreSQL.Query.IsPasswordAcceptable(userPasswordParameter.NewPassword, userEmail))
            {
                return BadRequest(new { Message = $"The new password must have {PostgreSQL.Constants.Password.MinimumLength} to {PostgreSQL.Constants.Password.MaximumLength} characters and must neither contain your e-mail address nor be a common password." });
            }

            UserCredential? userCredential_New = PostgreSQL.Create.UserCredential(userEmail, userPasswordParameter.NewPassword);
            if (userCredential_New is null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            bool changed;
            try
            {
                changed = await userPostgreSQLConverter.ChangePasswordAsync(userCredential_New, userPasswordParameter.EndAccessTokens ?? true, cancellationToken: cancellationToken);
            }
            finally
            {
                // The check of this very request has just remembered the old moment. Dropped even when the call
                // failed, because a commit can succeed and its answer be lost.
                sessionValidityStore.Forget(userEmail);
            }

            if (!changed)
            {
                return NotFound();
            }

            // The moment is compared in whole seconds, so it does not end the presented token when both fall in the same one.
            string? jti = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
            JwtSecurityToken? jwtSecurityToken = ReadPresentedToken();
            if (!string.IsNullOrWhiteSpace(jti) && jwtSecurityToken is not null)
            {
                tokenRevocationStore.Revoke(jti, new DateTimeOffset(jwtSecurityToken.ValidTo, TimeSpan.Zero));
            }

            // sessions_valid_from is the database clock and token times are this host's, so the new token takes the
            // later of the two: a database running ahead would otherwise refuse the token it has just answered.
            DateTimeOffset dateTimeOffset = DateTimeOffset.UtcNow;
            try
            {
                DateTimeOffset? dateTimeOffset_ValidFrom = await userPostgreSQLConverter.GetSessionsValidFromAsync(userEmail, cancellationToken: cancellationToken);
                if (dateTimeOffset_ValidFrom > dateTimeOffset)
                {
                    dateTimeOffset = dateTimeOffset_ValidFrom.Value;
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                // The password is already changed, so the request still answers its token.
                Serilog.Modify.Log(exception, "{Type}: the moment the sessions of {Email} became valid could not be read back", nameof(UserController), userEmail);
            }

            string? tokenString = securityKeyManager.TokenString(userEmail, dateTimeOffset, dateTimeOffset);
            if (tokenString is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "Token could not be issued for {Email}", userEmail);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            Serilog.Modify.Log("Password changed for {Email}", userEmail);
            return Ok(new { Token = tokenString });
        }
    }
}
