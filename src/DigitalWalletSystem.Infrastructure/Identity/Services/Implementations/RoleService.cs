using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Abstractions.Services;
using DigitalWalletSystem.Application.Common.Errors;
using DigitalWalletSystem.Infrastructure.Identity.Access;
using DigitalWalletSystem.Infrastructure.Identity.Models;
using DigitalWalletSystem.Shared.Errors;
using DigitalWalletSystem.Shared.Results;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Identity.Services.Implementations
{
    internal class RoleService(IUnitOfWork unitOfWork) : IRoleService
    {


        public async Task<Result> AssignDefaultRoleAsync(long userId)
       => await AssignRoleAsync(userId, "User"); // default role name

        public async Task<Result> AssignRoleAsync(long userId, string roleName)
        {
            var user = await unitOfWork.GetRepository<ApplicationUser>().GetById(userId);
            if (user is null)
                return Result.NotFound(AuthErrorMessages.USER_NOT_FOUND);

            var role = await unitOfWork.GetRepository<Role>()
                .FirstOrDefaultAsync(r => r.Name == roleName);

            if (role is null)
                return Result.NotFound("Role not found.");

            user.RoleId = role.Id;
            await unitOfWork.Commit();
            return Result.Success("Role assigned successfully.");
        }

        public async Task<IEnumerable<string>> GetAllRolesAsync()
        {
            var repository= unitOfWork.GetRepository<Role>();

            return await repository.GetAllAsIQueryableAsync().Select(r => r.Name).ToListAsync();
        }

        public Task<IEnumerable<string>> GetRolesByUserIdAsync(long userId)
        {
            throw new NotImplementedException();
        }

        public Task<Result> RevokeRoleAsync(long userId, string roleName)
        {
            throw new NotImplementedException();
        }


       


    }
}
