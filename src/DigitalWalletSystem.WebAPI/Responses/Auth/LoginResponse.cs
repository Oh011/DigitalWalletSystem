using DigitalWalletSystem.Application.Features.Authentication.Dtos.Results;
using DigitalWalletSystem.Domain.Enums;

namespace DigitalWalletSystem.WebAPI.Responses.Auth
{
    public record LoginResponse(
       string AccessToken,
       long UserId,
       string UserName,
       string Email,
       string Role,
       string AccountStatus,
       long? WalletUserId,
       KycStatus? KycStatus
   )
    {


        public static LoginResponse FromResult(LoginResult result)
        {
            return new LoginResponse(
                AccessToken: result.AccessToken,
                UserId: result.UserId,
                UserName: result.UserName,
                AccountStatus: result.AccountStatus,
                Email: result.Email,
                Role: result.Role,
                WalletUserId: result.WalletUserId,
                KycStatus: result.KycStatus
            );
        }
    }
}
