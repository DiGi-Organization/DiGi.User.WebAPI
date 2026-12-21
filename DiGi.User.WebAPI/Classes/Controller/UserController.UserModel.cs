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
        /// <para>Session only, like every route of this group: a personal access token is refused, and so is a call of an AI model (403 <c>NotForModels</c>).</para>
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the connections, 401 without a session, 403 for a call of an AI model, or 500 when they could not be read.</returns>
        [HttpGet("models", Name = $"{nameof(UserController)}_{nameof(GetModelsAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(typeof(List<UserModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetModelsAsync(CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(GetModelsAsync));

            if (ModelRefusal(false, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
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
        /// Connects an AI model to the authenticated user's account: a cloud service with an encrypted key, or a model on the user's own computer. It is never the default at first. At most the effective value of <c>assistant.maxOwnModels</c> connections may exist.
        /// <para>Needs a fresh session (a password entered within <see cref="DiGi.WebAPI.Constants.Session.FreshMinutes"/> minutes), and is closed to AI models. The body is JSON only, of at most <see cref="Constants.UserModel.RequestByteCount_Maximum"/> bytes.</para>
        /// </summary>
        /// <param name="userModelParameter">The connection.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/>: 200 when it was added, 400 for an invalid value, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when the account does not exist, 409 when the name or the identifier is taken or the account has the maximum, 413 when the body is too large, 415 when it is not JSON, 500 when it could not be stored, 503 when the limit could not be read.</returns>
        [HttpPost("models", Name = $"{nameof(UserController)}_{nameof(CreateModelAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [RequestSizeLimit(Constants.UserModel.RequestByteCount_Maximum)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> CreateModelAsync([FromBody] UserModelParameter? userModelParameter, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(CreateModelAsync));

            if (ModelRefusal(true, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            if (JsonBodyRefusal() is IActionResult actionResult_Body)
            {
                return actionResult_Body;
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

            // The limit comes from the effective value of assistant.maxOwnModels; one that cannot be read refuses the
            // add (24 §7 rule 9: a value that cannot be read never opens) rather than falling back to a default.
            AssistantSettingResult? assistantSettingResult_Maximum = await ModelSettingAsync(userEmail, Constants.AssistantSetting.MaxOwnModels, cancellationToken);
            if (assistantSettingResult_Maximum is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "The limit on the models of {Email} could not be read", userEmail);
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new { Message = "The limit on the number of models could not be read. Try again." });
            }

            int count_Maximum = (int)assistantSettingResult_Maximum.Value;
            UserModelChange userModelChange = await userPostgreSQLConverter.InsertUserModelAsync(userEmail, userModel, userModelKey, count_Maximum, cancellationToken: cancellationToken);
            return ModelChangeResult(userModelChange, id, userEmail, "added", count_Maximum);
        }

        /// <summary>
        /// Changes the name and the model of a connection of the authenticated user and, when the body holds one, replaces its key. The kind, the service and the machine never change.
        /// <para>Needs a fresh session, and is closed to AI models.</para>
        /// </summary>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="userModelParameter">The new name and model, and the new encrypted key or null to keep the stored one.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/>: 200 when it was changed, 400 for an invalid value, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when this account has no such connection, 409 when the name is taken, 413 when the body is too large, 415 when it is not JSON, 500 when it could not be stored.</returns>
        [HttpPost("models/{id:guid}/update", Name = $"{nameof(UserController)}_{nameof(UpdateModelAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [RequestSizeLimit(Constants.UserModel.RequestByteCount_Maximum)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateModelAsync([FromRoute(Name = "id")] Guid id, [FromBody] UserModelParameter? userModelParameter, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(UpdateModelAsync));

            if (ModelRefusal(true, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            if (JsonBodyRefusal() is IActionResult actionResult_Body)
            {
                return actionResult_Body;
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
        /// <returns>An <see cref="IActionResult"/>: 200 when it was set, 401 without a session, 403 for a session that is not fresh or a call of an AI model, 404 when this account has no such connection, 413 when the body is too large, 415 when it is not JSON.</returns>
        [HttpPost("models/{id:guid}/default", Name = $"{nameof(UserController)}_{nameof(SetModelDefaultAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [RequestSizeLimit(Constants.UserModel.RequestByteCount_Maximum)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        public async Task<IActionResult> SetModelDefaultAsync([FromRoute(Name = "id")] Guid id, [FromQuery(Name = "isdefault")] bool? isDefault = null, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(SetModelDefaultAsync));

            if (ModelRefusal(true, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            if (JsonBodyRefusal() is IActionResult actionResult_Body)
            {
                return actionResult_Body;
            }

            bool changed = await userPostgreSQLConverter.SetUserModelDefaultAsync(userEmail, id, isDefault ?? true, cancellationToken: cancellationToken);
            return ModelChangeResult(changed ? UserModelChange.Done : UserModelChange.NotFound, id, userEmail, isDefault ?? true ? "made the default" : "no longer the default");
        }

        /// <summary>
        /// Writes the status of a connection of the authenticated user in one call: the result of a test the web server made, the time of its last use, and its key encrypted again with a newer secret. Every part is optional and nothing else changes; a key whose version is not higher than the stored one refuses the whole call, so a thief of a session cannot downgrade what the user's web server holds.
        /// <para>It needs no fresh session, because a user may test a connection at any time, and is closed to AI models. The body is JSON only, of at most <see cref="Constants.UserModel.RequestByteCount_Maximum"/> bytes.</para>
        /// </summary>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="userModelStatusParameter">The status to write; an empty body changes nothing.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/>: 200 when it was stored, 400 for a missing or unknown outcome or a malformed key, 401 without a session, 403 for a call of an AI model, 404 when this account has no such connection, 409 when the key is not encrypted with a newer secret, 413 when the body is too large, 415 when it is not JSON.</returns>
        [HttpPost("models/{id:guid}/status", Name = $"{nameof(UserController)}_{nameof(SetModelStatusAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [RequestSizeLimit(Constants.UserModel.RequestByteCount_Maximum)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        public async Task<IActionResult> SetModelStatusAsync([FromRoute(Name = "id")] Guid id, [FromBody] UserModelStatusParameter? userModelStatusParameter, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(SetModelStatusAsync));

            if (ModelRefusal(false, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            if (JsonBodyRefusal() is IActionResult actionResult_Body)
            {
                return actionResult_Body;
            }

            if (userModelStatusParameter?.TestResult is UserModelTestResult userModelTestResult && (userModelTestResult == UserModelTestResult.Undefined || !Enum.IsDefined(userModelTestResult)))
            {
                return BadRequest(new { Message = "Unknown test result." });
            }

            UserModelKey? userModelKey = userModelStatusParameter?.Key.UserModelKey();
            if (userModelStatusParameter?.Key is not null && userModelKey is null)
            {
                return BadRequest(new { Message = "The encrypted key is not valid." });
            }

            UserModelChange userModelChange = await userPostgreSQLConverter.SetUserModelStatusAsync(userEmail, id, userModelStatusParameter?.TestResult, userModelStatusParameter?.Used, userModelKey, userModelStatusParameter?.Key?.Hint, cancellationToken: cancellationToken);
            return ModelChangeResult(userModelChange, id, userEmail, "reported");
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

        private IActionResult ModelChangeResult(UserModelChange userModelChange, Guid id, string userEmail, string action, int count_Maximum = Constants.UserModel.Count_Maximum)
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
                    return Conflict(new { Reason = nameof(UserModelChange.LimitReached), Message = $"At most {count_Maximum} models; remove one first." });

                case UserModelChange.IdentifierTaken:
                    return Conflict(new { Reason = nameof(UserModelChange.IdentifierTaken), Message = "The identifier is already in use." });

                case UserModelChange.KeyVersionNotHigher:
                    return Conflict(new { Reason = nameof(UserModelChange.KeyVersionNotHigher), Message = "The key is not encrypted with a newer secret than the stored one." });

                default:
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "AI model {Id} could not be stored", id);
                    return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        private ObjectResult? JsonBodyRefusal()
        {
            // Every POST of the group takes application/json only (10 §6): a form or plain text never reaches the body.
            if (!Request.HasJsonContentType())
            {
                return StatusCode(StatusCodes.Status415UnsupportedMediaType, new { Message = "Send the body as application/json." });
            }

            return null;
        }

        private async Task<AssistantSettingResult?> ModelSettingAsync(string userEmail, string key, CancellationToken cancellationToken)
        {
            try
            {
                List<AssistantSettingResult>? assistantSettingResults = await userPostgreSQLConverter.GetAssistantSettingsAsync(userEmail, cancellationToken: cancellationToken);
                foreach (AssistantSettingResult? assistantSettingResult in assistantSettingResults ?? [])
                {
                    if (string.Equals(assistantSettingResult?.Key, key, StringComparison.Ordinal))
                    {
                        return assistantSettingResult;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception)
            {
                // A value that cannot be read is an error to the caller, never a default (24 §7 rule 9); the caller names the failure.
            }

            return null;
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
