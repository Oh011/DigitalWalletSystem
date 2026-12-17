using DigitalWalletSystem.Api.Extensions;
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
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController(IMediator mediator) : ControllerBase
    {
 

        [HttpGet("me")]
        [ProducesResponseType(typeof(ApiResponse<MyProfileDto>),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> GetMyProfile(
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetMyProfileQuery(),
                cancellationToken);

            return result.ToApiResponse();
        }


        [HttpPut("me")]
        [ProducesResponseType(typeof(ApiResponse<MyProfileDto>),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> UpdateMyProfile(
    [FromBody] UpdateMyProfileCommand command,
    CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);

            return result.ToApiResponse();
        }


    }
    }
