using DigitalWalletSystem.Application.Features.Admin.UserManagement.Commands;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Queries;
using DigitalWalletSystem.WebAPI.Extensions;
using DigitalWalletSystem.WebAPI.Responses.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigitalWalletSystem.WebAPI.Controllers
{



    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/users")]
    public class AdminUsersController(IMediator mediator) : ControllerBase
    {

        /// <summary>
        /// Gets a paginated list of users with optional filtering and sorting.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse>> GetUsers(
            [FromQuery] GetUsersQuery query,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(query, cancellationToken);
            return result.ToApiResponse();
        }


        /// <summary>
        /// Gets detailed information about a specific user.
        /// </summary>
        [HttpGet("{userId:long}")]
        public async Task<ActionResult<ApiResponse>> GetUserDetails(
            [FromRoute] long userId,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetUserDetailsQuery(userId),
                cancellationToken);

            return result.ToApiResponse();
        }


        [HttpPatch("{userId:long}/suspend")]
        public async Task<ActionResult<ApiResponse>> SuspendUser(
    long userId,
    CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new SuspendUserCommand(userId),
                cancellationToken);

            return result.ToApiResponse();
        }

        [HttpPatch("{userId:long}/reactivate")]
        public async Task<ActionResult<ApiResponse>> ReactivateUser(
            long userId,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new ReactivateUserCommand(userId),
                cancellationToken);

            return result.ToApiResponse();
        }


    }
}
