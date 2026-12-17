using DigitalWalletSystem.Api.Extensions;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Features.Authentication.Commands;
using DigitalWalletSystem.Application.Features.Authentication.Dtos.Results;
using DigitalWalletSystem.Shared.Results;
using DigitalWalletSystem.WebAPI.Responses.Api;
using DigitalWalletSystem.WebAPI.Responses.Auth;
using DigitalWalletSystem.WebAPI.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Net;

namespace DigitalWalletSystem.WebAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthenticationController(IMediator mediator, CookieService cookieService) : ControllerBase
    {
        /// <summary>
        /// Registers a new user account and sends an email confirmation link.
        /// </summary>
        /// <remarks>Anonymous. Creates the identity user (and domain user via orchestration) and queues a confirmation email.</remarks>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<IApiResponse>> Register(RegisterUserCommand command)
        {
            var result = await mediator.Send(command);
            var response = result.ToApiResponse();
            return StatusCode(response.StatusCode, response);
        }

        /// <summary>
        /// Authenticates a user with email and password, returning an access token and setting a refresh token cookie.
        /// </summary>
        /// <remarks>Anonymous. On success, sets an HttpOnly refresh token cookie and returns the access token in the response body.</remarks>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<IApiResponse>> Login(LoginUserCommand command)
        {
            var result = await mediator.Send(command);

            if (result.IsSuccess && result.Value is not null)
            {
                cookieService.SetRefreshToken(result.Value.RefreshToken, result.Value.RefreshTokenExpiration);
                return Ok(ApiResponseFactory.Success(LoginResponse.FromResult(result.Value)));
            }

            return StatusCode(result.ToApiResponse().StatusCode, result.ToApiResponse());
        }

        /// <summary>
        /// Exchanges a valid refresh token for a new access token, rotating the refresh token.
        /// </summary>
        /// <remarks>Anonymous. Refresh token is read from the HttpOnly cookie if present, otherwise from the request body (mobile clients).</remarks>
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<ActionResult<IApiResponse>> RefreshToken([FromBody] RefreshAccessTokenCommand request)
        {
            var refreshToken = Request.Cookies["refreshToken"] ?? request.RefreshToken;

            if (string.IsNullOrEmpty(refreshToken))
            {
                if (request.RefreshToken == null)
                    return Unauthorized(ApiResponseFactory.Failure("UnAuthorized", HttpStatusCode.Unauthorized));

                refreshToken = request.RefreshToken;
            }

            request.RefreshToken = refreshToken;

            var result = await mediator.Send(request);

            if (result.IsSuccess && result.Value is not null)
            {
                cookieService.SetRefreshToken(result.Value.RefreshToken, result.Value.RefreshTokenExpiration);
                return Ok(ApiResponseFactory.Success(new AuthenticationResponse(
                    result.Value.Email, result.Value.UserId, result.Value.UserName, result.Value.AccessToken)));
            }

            var response = result.ToApiResponse();
            return StatusCode(response.StatusCode, response);
        }

        /// <summary>
        /// Confirms a user's email address using the token sent via the confirmation email link.
        /// </summary>
        /// <remarks>Anonymous. GET because the link is clicked directly from the email client.</remarks>
        [HttpGet("confirm-email")]
        [AllowAnonymous]
        public async Task<ActionResult<IApiResponse>> ConfirmEmail([FromQuery] ConfirmEmailCommand command)
        {
            var result = await mediator.Send(command);
            var response = result.ToApiResponse();
            return StatusCode(response.StatusCode, response);
        }

        /// <summary>
        /// Resends the email confirmation link to the specified email address.
        /// </summary>
        /// <remarks>Anonymous. Rate-limited per account to prevent mail-bombing.</remarks>
        [HttpPost("resend-confirmation")]
        [AllowAnonymous]
        public async Task<ActionResult<IApiResponse>> ResendConfirmEmail(ResendConfirmationEmailCommand command)
        {
            var result = await mediator.Send(command);
            var response = result.ToApiResponse();
            return StatusCode(response.StatusCode, response);
        }

        /// <summary>
        /// Sends a password reset link to the given email if an account exists.
        /// </summary>
        /// <remarks>Anonymous. Always returns a generic success response, regardless of whether the email exists, to prevent account enumeration.</remarks>
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<ActionResult<IApiResponse>> ForgotPassword(ForgotPasswordCommand command)
        {
            var result = await mediator.Send(command);
            var response = result.ToApiResponse();
            return StatusCode(response.StatusCode, response);
        }

        /// <summary>
        /// Resets a user's password using a valid reset token from the password reset email.
        /// </summary>
        /// <remarks>Anonymous. Consumes the reset token, updates the password hash, and revokes all existing sessions.</remarks>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<ActionResult<IApiResponse>> ResetPassword(ResetPasswordCommand command)
        {
            var result = await mediator.Send(command);
            var response = result.ToApiResponse();
            return StatusCode(response.StatusCode, response);
        }

        /// <summary>
        /// Changes the password for the currently authenticated user.
        /// </summary>
        /// <remarks>Requires authentication. Verifies the old password before updating to the new one.</remarks>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<ActionResult<IApiResponse>> ChangePassword(ChangePasswordCommand command)
        {
            var result = await mediator.Send(command);
            var response = result.ToApiResponse();
            return StatusCode(response.StatusCode, response);
        }


        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<ActionResult<IApiResponse>> LogOut(
            [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] LogOutCommanad? request)
        {
            var refreshToken = Request.Cookies["refreshToken"] ?? request?.RefreshToken;

            var result = await mediator.Send(new LogOutCommanad { RefreshToken = refreshToken });
            var response = result.ToApiResponse();

            cookieService.RemoveRefreshToken();

            return StatusCode(response.StatusCode, response);
        }
    }

}
