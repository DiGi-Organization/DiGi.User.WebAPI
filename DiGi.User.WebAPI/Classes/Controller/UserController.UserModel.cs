using DiGi.User.Classes;
using DiGi.User.Enums;
using DiGi.WebAPI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.Classes
{
    public partial class UserController
    {
        /// <summary>
        /// Lists the AI models the authenticated user connected, in the order they were added. A key is never returned, only its last characters.
        /// <para>Session only, like every route of this group: a personal access token is refused.</para>
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the connections, 401 without a session, or 500 when they could not be read.</returns>
        [HttpGet("models", Name = $"{nameof(UserController)}_{nameof(GetModelsAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(typeof(List<UserModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetModelsAsync(CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(GetModelsAsync));

            string userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(userEmail))
            {
                return Unauthorized();
            }

            List<UserModel>? userModels = await userPostgreSQLConverter.GetUserModelsAsync(userEmail, cancellationToken: cancellationToken);
            if (userModels is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "AI models could not be read");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            return Content(Core.Convert.ToSystem_String(userModels) ?? "[]", "application/json");
        }

        /// <summary>
        /// Connects an AI model to the authenticated user's account: a cloud service with an encrypted key, or a model on the user's own computer. It is never the default at first.
        /// <para>Needs a fresh session (a password entered within <see cref="DiGi.WebAPI.Constants.Session.FreshMinutes"/> minutes), and is closed to AI models.</para>
        /// </summary>
        /// <param name="userModelParameter">The connection.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/>: 200 when it was added, 400 for an invalid value, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when the account does not exist, 409 when the name or the identifier is taken or the account has the maximum, 500 when it could not be stored.</returns>
        [HttpPost("models", Name = $"{nameof(UserController)}_{nameof(CreateModelAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateModelAsync([FromBody] UserModelParameter? userModelParameter, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(CreateModelAsync));

            if (ModelRefusal(true, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            if (userModelParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest(new { Message = "The connection has no identifier." });
            }

            if (ModelTextRefusal(userModelParameter, out string name, out string model) is IActionResult actionResult_Text)
            {
                return actionResult_Text;
            }

            string? provider = null;
            UserModelKey? userModelKey = null;
            Guid? nodeId = null;

            switch (userModelParameter.Kind)
            {
                case UserModelKind.Cloud:
                    userModelKey = userModelParameter.Key.UserModelKey();
                    if (!Query.TryGetText(userModelParameter.Provider, Constants.UserModel.ProviderMaxLength, out provider) || userModelKey is null || userModelParameter.NodeId is not null)
                    {
                        return BadRequest(new { Message = "A cloud service needs its name and an encrypted key, and no machine." });
                    }

                    break;

                case UserModelKind.OwnComputer:
                    nodeId = userModelParameter.NodeId;
                    if (nodeId is null || nodeId == Guid.Empty || userModelParameter.Key is not null || userModelParameter.Provider is not null)
                    {
                        return BadRequest(new { Message = "A model on your computer needs its machine, and neither a service nor a key." });
                    }

                    break;

                default:
                    return BadRequest(new { Message = "Unknown kind of model." });
            }

            UserModel userModel = new(
                id,
                userModelParameter.Kind,
                name,
                provider,
                model,
                userModelParameter.Key?.Hint,
                nodeId,
                false,
                DateTimeOffset.UtcNow,
                null,
                null,
                UserModelTestResult.Undefined);

            UserModelChange userModelChange = await userPostgreSQLConverter.InsertUserModelAsync(userEmail, userModel, userModelKey, Constants.UserModel.Count_Maximum, cancellationToken: cancellationToken);
            return ModelChangeResult(userModelChange, id, userEmail, "added");
        }

        /// <summary>
        /// Changes the name and the model of a connection of the authenticated user and, when the body holds one, replaces its key. The kind, the service and the machine never change.
        /// <para>Needs a fresh session, and is closed to AI models.</para>
        /// </summary>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="userModelParameter">The new name and model, and the new encrypted key or null to keep the stored one.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/>: 200 when it was changed, 400 for an invalid value, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when this account has no such connection, 409 when the name is taken, 500 when it could not be stored.</returns>
        [HttpPost("models/{id:guid}/update", Name = $"{nameof(UserController)}_{nameof(UpdateModelAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateModelAsync([FromRoute(Name = "id")] Guid id, [FromBody] UserModelParameter? userModelParameter, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(UpdateModelAsync));

            if (ModelRefusal(true, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            if (ModelTextRefusal(userModelParameter, out string name, out string model) is IActionResult actionResult_Text)
            {
                return actionResult_Text;
            }

            UserModelKey? userModelKey = userModelParameter?.Key.UserModelKey();
            if (userModelParameter?.Key is not null && userModelKey is null)
            {
                return BadRequest(new { Message = "The encrypted key is not valid." });
            }

            UserModelChange userModelChange = await userPostgreSQLConverter.UpdateUserModelAsync(userEmail, id, name, model, userModelKey, userModelParameter?.Key?.Hint, cancellationToken: cancellationToken);
            return ModelChangeResult(userModelChange, id, userEmail, "changed");
        }

        /// <summary>
        /// Deletes a connection of the authenticated user with its encrypted key. A connection of another account answers 404 like an unknown one.
        /// <para>Needs a fresh session, and is closed to AI models.</para>
        /// </summary>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/>: 200 when it was deleted, 400 without an identifier, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when this account has no such connection.</returns>
        [HttpDelete("models", Name = $"{nameof(UserController)}_{nameof(DeleteModelAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteModelAsync([FromQuery(Name = "id")] Guid? id, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(DeleteModelAsync));

            if (ModelRefusal(true, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            // Nullable binding on purpose: an absent id must be refused rather than read as Guid.Empty.
            if (id is not Guid id_Value || id_Value == Guid.Empty)
            {
                return BadRequest();
            }

            bool deleted = await userPostgreSQLConverter.DeleteUserModelAsync(userEmail, id_Value, cancellationToken: cancellationToken);
            return ModelChangeResult(deleted ? UserModelChange.Done : UserModelChange.NotFound, id_Value, userEmail, "deleted");
        }

        /// <summary>
        /// Makes a connection of the authenticated user the one new chats start with, in place of any other, or takes that away from it, so that new chats start with DiGi's model again.
        /// <para>Needs a fresh session, and is closed to AI models.</para>
        /// </summary>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="isDefault">False to take the default away; absent or true to set it.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/>: 200 when it was set, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when this account has no such connection.</returns>
        [HttpPost("models/{id:guid}/default", Name = $"{nameof(UserController)}_{nameof(SetModelDefaultAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SetModelDefaultAsync([FromRoute(Name = "id")] Guid id, [FromQuery(Name = "isdefault")] bool? isDefault = null, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(SetModelDefaultAsync));

            if (ModelRefusal(true, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            bool changed = await userPostgreSQLConverter.SetUserModelDefaultAsync(userEmail, id, isDefault ?? true, cancellationToken: cancellationToken);
            return ModelChangeResult(changed ? UserModelChange.Done : UserModelChange.NotFound, id, userEmail, isDefault ?? true ? "made the default" : "no longer the default");
        }

        /// <summary>
        /// Stores the outcome of a test the web server made of a connection of the authenticated user, with the present time.
        /// <para>It needs no fresh session, because a user may test a connection at any time, and is closed to AI models.</para>
        /// </summary>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="userModelTestParameter">The outcome.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/>: 200 when it was stored, 400 for a missing or unknown outcome, 401 without a session, 403 for a call of an AI model, 404 when this account has no such connection.</returns>
        [HttpPost("models/{id:guid}/test", Name = $"{nameof(UserController)}_{nameof(SetModelTestResultAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SetModelTestResultAsync([FromRoute(Name = "id")] Guid id, [FromBody] UserModelTestParameter? userModelTestParameter, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(SetModelTestResultAsync));

            if (ModelRefusal(false, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            if (userModelTestParameter?.TestResult is not UserModelTestResult userModelTestResult || userModelTestResult == UserModelTestResult.Undefined || !Enum.IsDefined(userModelTestResult))
            {
                return BadRequest(new { Message = "Unknown test result." });
            }

            bool changed = await userPostgreSQLConverter.SetUserModelTestResultAsync(userEmail, id, userModelTestResult, cancellationToken: cancellationToken);
            return ModelChangeResult(changed ? UserModelChange.Done : UserModelChange.NotFound, id, userEmail, "tested");
        }

        /// <summary>
        /// Returns the encrypted key of a cloud connection of the authenticated user, for one call of the web server, and notes the time of that use.
        /// <para>It is useless without the web server's secret, and a browser never needs it. It is closed to AI models.</para>
        /// </summary>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the <see cref="UserModelKey"/>, 401 without a session, 403 for a call of an AI model, 404 when this account has no such connection or it has no key.</returns>
        [HttpGet("models/{id:guid}/secret", Name = $"{nameof(UserController)}_{nameof(GetModelSecretAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(typeof(UserModelKey), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetModelSecretAsync([FromRoute(Name = "id")] Guid id, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(GetModelSecretAsync));

            if (ModelRefusal(false, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            UserModelKey? userModelKey = await userPostgreSQLConverter.UseUserModelKeyAsync(userEmail, id, cancellationToken: cancellationToken);
            if (userModelKey is null || Core.Convert.ToSystem_String(userModelKey) is not string json)
            {
                return NotFound();
            }

            Response.Headers.CacheControl = "no-store";
            return Content(json, "application/json");
        }

        private ObjectResult Forbidden(string reason, string message)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { Reason = reason, Message = message });
        }

        private IActionResult ModelChangeResult(UserModelChange userModelChange, Guid id, string userEmail, string action)
        {
            switch (userModelChange)
            {
                case UserModelChange.Done:
                    Serilog.Modify.Log("AI model {Id} of {Email} {Action}", id, userEmail, action);
                    return Ok(new { Id = id });

                case UserModelChange.NotFound:
                    return NotFound();

                case UserModelChange.NameTaken:
                    return Conflict(new { Reason = nameof(UserModelChange.NameTaken), Message = "You already have a model with this name." });

                case UserModelChange.LimitReached:
                    return Conflict(new { Reason = nameof(UserModelChange.LimitReached), Message = $"At most {Constants.UserModel.Count_Maximum} models; remove one first." });

                case UserModelChange.IdentifierTaken:
                    return Conflict(new { Reason = nameof(UserModelChange.IdentifierTaken), Message = "The identifier is already in use." });

                default:
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "AI model {Id} could not be stored", id);
                    return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        private IActionResult? ModelRefusal(bool isFreshRequired, out string userEmail)
        {
            userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
            if (string.IsNullOrWhiteSpace(userEmail))
            {
                return Unauthorized();
            }

            // Any value closes the route: the header can only lower what a request may do, so an unknown subject is refused too.
            if (Request.Headers.ContainsKey(Constants.Session.SubjectHeaderName))
            {
                return Forbidden("NotForModels", "An AI model cannot do this.");
            }

            if (isFreshRequired && !User.IsSessionFresh())
            {
                return Forbidden("SessionNotFresh", "Sign in again to change your AI models.");
            }

            return null;
        }

        private BadRequestObjectResult? ModelTextRefusal(UserModelParameter? userModelParameter, out string name, out string model)
        {
            name = string.Empty;
            model = string.Empty;

            if (!Query.TryGetText(userModelParameter?.Name, Constants.UserModel.NameMaxLength, out string? name_Value))
            {
                return BadRequest(new { Message = $"Give the model a name of 1 to {Constants.UserModel.NameMaxLength} characters." });
            }

            if (!Query.TryGetText(userModelParameter?.Model, Constants.UserModel.ModelMaxLength, out string? model_Value))
            {
                return BadRequest(new { Message = $"Choose a model; its name has at most {Constants.UserModel.ModelMaxLength} characters." });
            }

            name = name_Value;
            model = model_Value;
            return null;
        }
    }
}
