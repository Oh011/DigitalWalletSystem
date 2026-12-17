
using DigitalWalletSystem.Application.Abstractions.Identity;
using DigitalWalletSystem.Application.Features.Authentication.Dtos.Internal;
using DigitalWalletSystem.Application.Features.Authentication.Dtos.Results;
using DigitalWalletSystem.Shared.Results;


namespace DigitalWalletSystem.Application.Abstractions.Security
{
    public interface IAuthenticationService
    {  
        Task<Result<long>> RegisterAsync(string Email, string Password,string UserName);
        Task<Result<UserDto>> LogInAsync(string Email, string Password, string DeviceId);


    }
}
