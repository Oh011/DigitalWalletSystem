
using DigitalWalletSystem.Api.Extensions;
using DigitalWalletSystem.Application.Common.Dtos;
using DigitalWalletSystem.Application.Features.Users.Commands;
using DigitalWalletSystem.Application.Features.Users.Dtos.Results;
using DigitalWalletSystem.Application.Features.Users.Queries;
using DigitalWalletSystem.WebAPI.Extensions;
using DigitalWalletSystem.WebAPI.Responses.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalWalletSystem.WebAPI.Controllers
{
    /// <summary>
    /// Provides endpoints for authenticated customers to manage their profiles
    /// and view their account status.
    /// </summary>
    [Authorize(Roles = "User")]
    [ApiController]
    [Route("api/users")]
    public class UsersController(IMediator mediator) : ControllerBase
    {
        /// <summary>
        /// Retrieves the profile of the currently authenticated customer.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the request.</param>
        /// <returns>The customer's profile information.</returns>
        /// <response code="200">The profile was retrieved successfully.</response>
        /// <response code="401">The user is not authenticated.</response>
        /// <response code="404">The customer profile was not found.</response>
        [HttpGet("me")]
        [ProducesResponseType(typeof(ApiResponse<MyProfileDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> GetMyProfile(
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetMyProfileQuery(),
                cancellationToken);

            return result.ToApiResponse();
        }

        /// <summary>
        /// Updates the editable profile information of the currently authenticated customer.
        /// </summary>
        /// <param name="command">The updated profile information.</param>
        /// <param name="cancellationToken">The token used to cancel the request.</param>
        /// <returns>The updated customer profile.</returns>
        /// <response code="200">The profile was updated successfully.</response>
        /// <response code="400">The supplied profile information is invalid.</response>
        /// <response code="401">The user is not authenticated.</response>
        /// <response code="404">The customer profile was not found.</response>
        [HttpPut("me")]
        [ProducesResponseType(typeof(ApiResponse<MyProfileDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> UpdateMyProfile(
            [FromBody] UpdateMyProfileCommand command,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);

            return result.ToApiResponse();
        }

        /// <summary>
        /// Retrieves the account, email confirmation, and KYC statuses
        /// of the currently authenticated customer.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel the request.</param>
        /// <returns>The customer's account status information.</returns>
        /// <response code="200">The account status was retrieved successfully.</response>
        /// <response code="401">The user is not authenticated.</response>
        /// <response code="404">The customer profile was not found.</response>
        [HttpGet("me/status")]
        [ProducesResponseType(typeof(ApiResponse<MyAccountStatusDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> GetMyAccountStatus(
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetMyAccountStatusQuery(),
                cancellationToken);

            return result.ToApiResponse();
        }


        /// <summary>
        /// Uploads or replaces the profile picture of the authenticated customer.
        /// </summary>
        /// <param name="file">The image file to upload.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The updated customer profile.</returns>
        [HttpPut("me/profile-picture")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(ApiResponse<MyProfileDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> UpdateProfilePicture(
     IFormFile file,
     CancellationToken cancellationToken)
        {
            await using var stream = file.OpenReadStream();

            var upload = new FileUpload
            {
                Content = stream,
                Length = file.Length,
                ContentType = file.ContentType
            };

            var command = new UpdateProfilePictureCommand(upload);

            var result = await mediator.Send(command, cancellationToken);

            return result.ToApiResponse();
        }
    }
}
