using DigitalWalletSystem.Application.Features.Admin.UserManagement.Dtos.Results;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Enums;
using DigitalWalletSystem.Domain.Enums;
using DigitalWalletSystem.Shared.Parameters;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Queries
{
    public class GetUsersQuery : PaginationQueryParameters,
    IRequest<Result<PaginatedResult<AdminUserListDto>>>
    {
        public string? SearchTerm { get; set; }

        public AccountStatus? AccountStatus { get; set; }

        public KycStatus? KycStatus { get; set; }

        public UserSortBy SortBy { get; set; } = UserSortBy.CreatedAt;

        public bool SortDescending { get; set; } = true;
    }
}
