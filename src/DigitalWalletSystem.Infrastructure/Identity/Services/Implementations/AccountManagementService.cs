using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Domain.Enums;
using DigitalWalletSystem.Infrastructure.Identity.Models;
using DigitalWalletSystem.Shared.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Identity.Services.Implementations
{
    public class AccountManagementService : IAccountManagementService
    {

        private readonly IUnitOfWork unitOfWork;
        private readonly ITokenService tokenService;

        public AccountManagementService(IUnitOfWork unitOfWork, ITokenService tokenService)
        {
            this.unitOfWork = unitOfWork;
            this.tokenService = tokenService;
        }
        public async Task<Result> ReactivateAsync(long userId, CancellationToken cancellationToken)
        {
            var repo = unitOfWork.GetRepository<ApplicationUser>();
            var user =await repo.FirstOrDefaultAsync(u => u.Id == userId);

            if(user == null)
                return Result.NotFound("User not found");


            if (user.Status != AccountStatus.Suspended)
                return Result.Conflict("Only suspended accounts can be reactivated.");

            user.Status = AccountStatus.Active;
            await unitOfWork.Commit();
            return Result.Success("User account reactivated successfully");
        }

        public async Task<Result> SuspendAsync(long userId, CancellationToken cancellationToken)
        {



            var repo = unitOfWork.GetRepository<ApplicationUser>();
            var user = await repo.FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return Result.NotFound("User not found");


            if (user.Status != AccountStatus.Active)
                return Result.Conflict("Only active accounts can be suspended.");

            user.Status = AccountStatus.Suspended;

            await unitOfWork.Commit();
            return Result.Success("User account suspended successfully");
        }
    }
}
