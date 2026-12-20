using DigitalWalletSystem.Application.Features.Admin.UserManagement.Dtos.Results;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Interfaces;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Queries;
using DigitalWalletSystem.Shared.Results;
using MediatR;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Handlers.Queries
{
    internal class GetUsersDetailsQueryHandler : IRequestHandler<GetUserDetailsQuery, Result<AdminUserDetailsDto?>>
    {


        private readonly IAdminUserQueryService _adminUserQueryService;


        public GetUsersDetailsQueryHandler(IAdminUserQueryService adminUserQueryService)
        {
            _adminUserQueryService = adminUserQueryService;
        }
        public async Task<Result<AdminUserDetailsDto?>> Handle(GetUserDetailsQuery request, CancellationToken cancellationToken)
        {



            var user = await _adminUserQueryService.GetUserDetailsAsync(
           request.UserId, cancellationToken);

            if (user is null)
                return Result<AdminUserDetailsDto?>.NotFound(
                    "User not found.");

            return Result<AdminUserDetailsDto?>.Success(user);
        }
    }
}
