using DigitalWalletSystem.Application.Features.Admin.UserManagement.Enums;
using DigitalWalletSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Dtos.Internal
{
    public class AdminUsersFilter
    {
        public string? SearchTerm { get; init; }
        public AccountStatus? AccountStatus { get; init; }
        public KycStatus? KycStatus { get; init; }

        public UserSortBy SortBy { get; init; }
        public bool SortDescending { get; init; }

        public int PageIndex { get; init; }
        public int PageSize { get; init; }
    }
}
