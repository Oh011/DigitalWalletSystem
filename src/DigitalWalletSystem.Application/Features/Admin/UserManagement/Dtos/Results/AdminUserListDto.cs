using DigitalWalletSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Dtos.Results
{
    public class AdminUserListDto
    {
        public long UserId { get; init; }
        public long WalletUserId { get; init; }

        public string UserName { get; init; } = null!;
        public string FirstName { get; init; } = null!;
        public string LastName { get; init; } = null!;
        public string Email { get; init; } = null!;

        public AccountStatus AccountStatus { get; init; }
        public bool IsEmailConfirmed { get; init; }
        public KycStatus KycStatus { get; init; }

        public DateTime CreatedAt { get; init; }
    }
}
