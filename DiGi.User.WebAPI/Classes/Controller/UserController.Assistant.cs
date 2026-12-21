using DiGi.User.Classes;
using DiGi.User.Enums;
using DiGi.WebAPI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.Classes
{
    public partial class UserController
    {
        /// <summary>
        /// Gives the authenticated user the effective values of the five assistant limits, where each comes from, the value of each level, the defaults, the ranges and today's use of both kinds of model. The web server reads it too, before it serves a message.
        /// <para>Session only: a personal access token is refused, and so is a call of an AI model (403 <c>NotForModels</c>), which must not loosen its own limits.</para>
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the settings and the use, 401 without a session, 403 for a call of an AI model, or 503 when they could not be read.</returns>
        [HttpGet("assistant/settings", Name = $"{nameof(UserController)}_{nameof(GetAssistantSettingsAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAssistantSettingsAsync(CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(GetAssistantSettingsAsync));

            if (AssistantRefusal(false, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            List<AssistantSettingResult>? assistantSettingResults;
            AssistantUsage? assistantUsage_Own;
            AssistantUsage? assistantUsage_Digi;
            try
            {
                assistantSettingResults = await userPostgreSQLConverter.GetAssistantSettingsAsync(userEmail, cancellationToken: cancellationToken);
                assistantUsage_Own = await userPostgreSQLConverter.GetAssistantUsageAsync(userEmail, true, cancellationToken: cancellationToken);
                assistantUsage_Digi = await userPostgreSQLConverter.GetAssistantUsageAsync(userEmail, false, cancellationToken: cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception)
            {
                // A table that cannot be read is an error to the caller, never a default (24 §7 rule 9).
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "The assistant settings of {Email} could not be read", userEmail);
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new { Message = "The settings could not be read. Try again." });
            }

            if (assistantSettingResults is null || assistantUsage_Own is null || assistantUsage_Digi is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "The assistant settings of {Email} could not be read", userEmail);
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new { Message = "The settings could not be read. Try again." });
            }

            JsonArray usage = [];
            usage.Add(JsonNode.Parse(Core.Convert.ToSystem_String(assistantUsage_Own) ?? "{}"));
            usage.Add(JsonNode.Parse(Core.Convert.ToSystem_String(assistantUsage_Digi) ?? "{}"));

            JsonObject jsonObject = new()
            {
                ["Settings"] = JsonNode.Parse(Core.Convert.ToSystem_String(assistantSettingResults) ?? "[]"),
                ["Usage"] = usage,
            };

            return Content(jsonObject.ToJsonString(), "application/json");
        }

        /// <summary>
        /// Sets or resets the one assistant limit the signed-in user owns for their own account: <c>assistant.ownMessagesPerDay</c>. Only stricter values are kept - the allowed value is the ceiling - and a value outside the range of the key is refused; both refusals name the range.
        /// <para>Needs a fresh session, and is closed to AI models. The body is JSON only, of at most <see cref="Constants.UserModel.RequestByteCount_Maximum"/> bytes.</para>
        /// </summary>
        /// <param name="assistantSettingParameter">The key and the new value, or null to reset it.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/>: 200 when it was stored, 400 for a value outside the range or looser than the allowed one, naming the range, 401 without a session, 403 for a session that is not fresh, a call of an AI model or a key the user may not set, 404 when the account does not exist, 413 when the body is too large, 415 when it is not JSON, 503 when the settings could not be read or stored.</returns>
        [HttpPost("assistant/settings", Name = $"{nameof(UserController)}_{nameof(SetAssistantSettingAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [RequestSizeLimit(Constants.UserModel.RequestByteCount_Maximum)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> SetAssistantSettingAsync([FromBody] AssistantSettingParameter? assistantSettingParameter, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(SetAssistantSettingAsync));

            if (AssistantRefusal(true, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            if (JsonBodyRefusal() is IActionResult actionResult_Body)
            {
                return actionResult_Body;
            }

            if (assistantSettingParameter?.Key is not string key || !string.Equals(key, Constants.AssistantSetting.OwnMessagesPerDay, StringComparison.Ordinal))
            {
                return Forbidden("NotForUser", "Only assistant.ownMessagesPerDay is yours to set.");
            }

            // Read for the range and the allowed value first: a table that cannot be read refuses the change (24 §7 rule 9).
            AssistantSettingResult? assistantSettingResult = await ModelSettingAsync(userEmail, key, cancellationToken);
            if (assistantSettingResult is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "The assistant setting {Key} of {Email} could not be read", key, userEmail);
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new { Message = "The settings could not be read. Try again." });
            }

            AssistantSettingChange assistantSettingChange;
            if (assistantSettingParameter.Value is not long value)
            {
                assistantSettingChange = await userPostgreSQLConverter.ResetAssistantSettingAsync(key, AssistantSettingSource.User, userEmail, "the user reset their own limit", cancellationToken: cancellationToken);
            }
            else
            {
                assistantSettingChange = await userPostgreSQLConverter.SetAssistantSettingAsync(key, AssistantSettingSource.User, userEmail, value, "the user set their own limit", cancellationToken: cancellationToken);
            }

            switch (assistantSettingChange)
            {
                case AssistantSettingChange.Done:
                    return Ok(new { Key = key, Value = assistantSettingParameter.Value });

                case AssistantSettingChange.OutOfRange:
                    return BadRequest(new { Message = $"Give a value from {assistantSettingResult.Minimum} to {assistantSettingResult.Maximum}." });

                case AssistantSettingChange.AboveAllowed:
                    return BadRequest(new { Message = $"Your own value can be stricter only: from {assistantSettingResult.Minimum} to {assistantSettingResult.Allowed}." });

                case AssistantSettingChange.NotFound:
                    return NotFound();

                case AssistantSettingChange.UnknownKey:
                    return Forbidden("NotForUser", "Only assistant.ownMessagesPerDay is yours to set.");

                default:
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "The assistant setting {Key} of {Email} could not be stored", key, userEmail);
                    return StatusCode(StatusCodes.Status503ServiceUnavailable, new { Message = "The setting could not be stored. Try again." });
            }
        }

        /// <summary>
        /// Adds the messages the web server served today on one kind of model to today's count, in one statement, and answers with the totals of the day. A negative count is refused, so nobody can win room with it.
        /// <para>Session only, and closed to AI models. The web server's call carries no such header. The body is JSON only, of at most <see cref="Constants.UserModel.RequestByteCount_Maximum"/> bytes.</para>
        /// </summary>
        /// <param name="assistantUsageParameter">The counts to add.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the totals of the day, 400 for a missing body or a negative count, 401 without a session, 403 for a call of an AI model, 413 when the body is too large, 415 when it is not JSON, or 503 when the count could not be read or written.</returns>
        [HttpPost("assistant/usage", Name = $"{nameof(UserController)}_{nameof(AddAssistantUsageAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [Authorize]
        [RequestSizeLimit(Constants.UserModel.RequestByteCount_Maximum)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> AddAssistantUsageAsync([FromBody] AssistantUsageParameter? assistantUsageParameter, CancellationToken cancellationToken = default)
        {
            Serilog.Modify.Log("{Type}:{Name} started", nameof(UserController), nameof(AddAssistantUsageAsync));

            if (AssistantRefusal(false, out string userEmail) is IActionResult actionResult)
            {
                return actionResult;
            }

            if (JsonBodyRefusal() is IActionResult actionResult_Body)
            {
                return actionResult_Body;
            }

            if (assistantUsageParameter is null)
            {
                return BadRequest(new { Message = "Send the counts." });
            }

            if (assistantUsageParameter.Messages < 0 || assistantUsageParameter.Tokens < 0)
            {
                return BadRequest(new { Message = "A count cannot be negative." });
            }

            AssistantUsage? assistantUsage = await userPostgreSQLConverter.AddAssistantUsageAsync(userEmail, assistantUsageParameter.OwnModel, assistantUsageParameter.Messages, assistantUsageParameter.Tokens, cancellationToken: cancellationToken);
            if (assistantUsage is null || Core.Convert.ToSystem_String(assistantUsage) is not string json)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "The assistant use of {Email} could not be counted", userEmail);
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new { Message = "Today's use could not be counted. Try again." });
            }

            return Content(json, "application/json");
        }

        private IActionResult? AssistantRefusal(bool isFreshRequired, out string userEmail)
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
                return Forbidden("SessionNotFresh", "Sign in again to change your assistant settings.");
            }

            return null;
        }
    }
}
