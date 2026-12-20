using DigitalWalletSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Dtos.Results
{
    public class AdminUserDetailsDto
    {
        // Authentication information
        public long UserId { get; init; }
        public string UserName { get; init; } = null!;
        public string Email { get; init; } = null!;
        public bool IsEmailConfirmed { get; init; }

        // Customer profile
        public long WalletUserId { get; init; }
        public string FirstName { get; init; } = null!;
        public string LastName { get; init; } = null!;
        public string? PhoneNumber { get; init; }
        public string? ProfilePictureUrl { get; set; }

        // Account status
        public AccountStatus AccountStatus { get; init; }
        public KycStatus KycStatus { get; init; }

        // Account information
        public DateTime CreatedAt { get; init; }

        //// Wallets
        public List<AdminUserWalletDto> Wallets { get; init; } = [];
    }
}
