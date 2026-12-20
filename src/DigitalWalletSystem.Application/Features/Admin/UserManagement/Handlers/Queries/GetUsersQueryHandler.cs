using DigitalWalletSystem.Application.Features.Admin.UserManagement.Dtos.Results;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Interfaces;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Queries;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Handlers.Queries
{
    internal class GetUsersQueryHandler:IRequestHandler<GetUsersQuery,Result<PaginatedResult<AdminUserListDto>>>
    {

        private readonly IAdminUserQueryService _adminUserQueryService;

        public GetUsersQueryHandler(IAdminUserQueryService adminUserQueryService)
        {
            _adminUserQueryService = adminUserQueryService;
        }


        public async Task<Result<PaginatedResult<AdminUserListDto>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            var result = await _adminUserQueryService.GetUsersAsync(request, cancellationToken);
            return Result<PaginatedResult<AdminUserListDto>>.Success(result);
        }
    }
}
