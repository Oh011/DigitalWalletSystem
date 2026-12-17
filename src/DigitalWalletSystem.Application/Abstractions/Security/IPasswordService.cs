using DigitalWalletSystem.Application.Features.Authentication.Dtos.Internal;
using DigitalWalletSystem.Shared.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Abstractions.Security
{
    public interface IPasswordService
    {



        public Task<Result> ForgotPasswordAsync(string email);
        public Task<Result<UserDto>> ResetPasswordAsync(string token, string newPassword);
        public Task<Result<long>> ChangePasswordAsync(long UserId, string currentPassword, string newPassword);
    }
}
