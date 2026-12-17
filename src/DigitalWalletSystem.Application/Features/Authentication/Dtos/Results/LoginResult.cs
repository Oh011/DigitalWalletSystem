using DigitalWalletSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Dtos.Results
{
    public record LoginResult(
      string AccessToken,
         string RefreshToken,
      DateTime RefreshTokenExpiration,
      long UserId,
      string UserName,
      string Email,
      string Role,
      string AccountStatus,
      long? WalletUserId,
      KycStatus? KycStatus
  );
}
