using DigitalWalletSystem.Application.Features.Admin.UserManagement.Dtos.Internal;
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

            var filter = new AdminUsersFilter
            {
                SearchTerm = request.SearchTerm,
                AccountStatus = request.AccountStatus,
                KycStatus = request.KycStatus,
                SortBy = request.SortBy,
                SortDescending = request.SortDescending,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };

            var users = await _adminUserQueryService.GetUsersAsync(
                filter, cancellationToken);

            return Result<PaginatedResult<AdminUserListDto>>.Success(users);
        }
    }
}
