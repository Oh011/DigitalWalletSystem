using DigitalWalletSystem.Application.Features.Admin.UserManagement.Dtos.Results;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Queries;
using DigitalWalletSystem.Shared.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Interfaces
{
    public interface IAdminUserQueryService
    {
        Task<PaginatedResult<AdminUserListDto>> GetUsersAsync(
            GetUsersQuery parameters,
            CancellationToken cancellationToken);

        Task<AdminUserDetailsDto?> GetUserDetailsAsync(
            long userId,
            CancellationToken cancellationToken);
    }
}
