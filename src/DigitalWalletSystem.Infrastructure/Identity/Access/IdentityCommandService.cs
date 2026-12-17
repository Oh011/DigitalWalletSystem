using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Common.Errors;
using DigitalWalletSystem.Infrastructure.Identity.Dtos;
using DigitalWalletSystem.Infrastructure.Identity.Models;
using DigitalWalletSystem.Shared.Errors;
using DigitalWalletSystem.Shared.Results;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Identity.Access
{
    internal class IdentityCommandService(IUnitOfWork unitOfWork)
    {


       public async Task<Result> CreateUserAsync(ApplicationUser user)
        {

            var repository=unitOfWork.GetRepository<ApplicationUser>();

            try
            {
                await repository.AddAsync(user);

                await unitOfWork.Commit();


            }

            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx)
                {
                    if (sqlEx.Number == 2601 || sqlEx.Number == 2627)
                    {



                        return Result.Conflict(AuthErrorMessages.USER_ALREADY_EXISTS);
                    }
                }

                throw; // unknown DB error
            }


            return Result.Success("User created successfully.");


        }

    }
}
