using DigitalWalletSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Dtos.Results
{



    public class AdminUserWalletDto
    {
        public long WalletId { get; init; }
        public string WalletNumber { get; init; } = null!;
        public decimal Balance { get; init; }
        public string CurrencyCode { get; init; } = null!;
        public WalletStatus Status { get; init; }
        public bool IsPrimary { get; init; }
    }

}
