using DigitalWalletSystem.Application.Features.Users.Dtos.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Users.Interfaces
{
    public interface IUserProfileQueryService
    {
        Task<MyProfileDto?> GetByAuthUserIdAsync(
            long authUserId,
            CancellationToken cancellationToken);


        Task<MyAccountStatusDto?> GetAccountStatusAsync(
     long authUserId,
     CancellationToken cancellationToken);
    }
}
