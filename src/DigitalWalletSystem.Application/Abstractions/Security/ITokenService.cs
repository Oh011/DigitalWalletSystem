using DigitalWalletSystem.Application.Features.Authentication.Dtos.Internal;
using DigitalWalletSystem.Application.Features.Authentication.Dtos.Results;
using DigitalWalletSystem.Shared.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Abstractions.Security
{
    public interface ITokenService
    {

        public Task<Result> RevokeAllUserSessionsAsync(long userId);

       
        public Task<RefreshTokenDto> IssueRefreshTokenForDeviceAsync(long userId, string DeviceId);


        public Task<Result> RevokeDeviceSessionAsync(string ? refershtoken);

        public Task<Result<UserDto>> RotateAccessTokenAsync(string refreshToken, string deviceId);
        public Task<string> IssueAccessTokenAsync(long userId, string Email, string UserName);
    }
}

