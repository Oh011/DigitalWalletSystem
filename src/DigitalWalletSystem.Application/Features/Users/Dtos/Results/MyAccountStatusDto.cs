using DigitalWalletSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Users.Dtos.Results
{
    public class MyAccountStatusDto
    {
        public AccountStatus AccountStatus { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public KycStatus KycStatus { get; set; }
    }
}
