
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Abstractions.Services;
using DigitalWalletSystem.Infrastructure.Identity.Enums;
using DigitalWalletSystem.Infrastructure.Identity.Models;
using DigitalWalletSystem.Infrastructure.Identity.Security;
using DigitalWalletSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DigitalWalletSystem.Infrastructure.Identity.DataSeeding
{
    internal class IdentityDbInitializer(ApplicationDbContext context,Hasher hasher,
       
      ILogger<IIdentityDbInitializer> logger,IRoleService roleService) : IIdentityDbInitializer
    {
        public async Task InitilaizeAssync()
        {

            try
            {


                if (context.Database.GetPendingMigrations().Any())
                    await context.Database.MigrateAsync();


                if (!await context.Roles.AnyAsync())
                {
                    var roles = new List<Role>
                {
                    new Role("Admin"),
                    new Role("User")
                };
                    foreach (var role in roles)
                    {
                        await context.Roles.AddAsync(role);
                    }


                    await context.SaveChangesAsync();
                }


                if (!await context.Users.AnyAsync(x => x.UserName == "admin"))
                {

                    var passwordhash = hasher.HashWithSalt("Admin#123");

                    var adminUser = new ApplicationUser
                    {
                        UserName = "admin",
                        Email = "Admin@Gamil.com",
                        PasswordHash = passwordhash.Hash,
                        PasswordSalt=passwordhash.Salt,
                        IsEmailConfirmed=true,
                        Status= AccountStatus.Active

                    };

                    await context.Users.AddAsync(adminUser);
                    await context.SaveChangesAsync();


                    await roleService.AssignRoleAsync(adminUser.Id, "Admin");


                }



            }




            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while initializing the identity database.",ex);
                throw;
            }



        }

    }
}
