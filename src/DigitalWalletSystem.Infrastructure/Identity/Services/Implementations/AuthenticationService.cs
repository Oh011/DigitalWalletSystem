using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Common.Errors;
using DigitalWalletSystem.Application.Features.Authentication.Dtos.Internal;
using DigitalWalletSystem.Infrastructure.Identity.Access;
using DigitalWalletSystem.Infrastructure.Identity.Enums;
using DigitalWalletSystem.Infrastructure.Identity.Models;
using DigitalWalletSystem.Infrastructure.Identity.Security;
using DigitalWalletSystem.Shared.Results;



namespace DigitalWalletSystem.Infrastructure.Identity.Services.Implementations
{
    internal class AuthenticationService( UserQueryService queryService, IUnitOfWork unitOfWork, IdentityCommandService commandService, Hasher passwordHasher, CredentialValidator validator) : IAuthenticationService
    {

        private const int MaxFailedAccessAttempts = 5; // could be configurable


        private bool CheckPassword(ApplicationUser user, string password)
        {

            return passwordHasher.VerifyWithSalt(password, user.PasswordHash, user.PasswordSalt);
        }



        private bool IsLockedOut(ApplicationUser user)
        {
            if (user.LockoutEnd.HasValue  && user.LockoutEnd <= DateTime.UtcNow)
            {
                
                ResetAccessFailedCount(user); // unlock the user    
                return false;
            }

            if (! user.LockoutEnd.HasValue) return false;

            return true;
        }

        private void AccessFailed(ApplicationUser user)
        {
            user.AccessFailedCount++;
            if (user.AccessFailedCount >= MaxFailedAccessAttempts)
            {
                //user.IsLocked = true;
                user.LockoutEnd = DateTime.UtcNow.AddMinutes(2);
            }
        }

        private void ResetAccessFailedCount(ApplicationUser user)
        {
            user.AccessFailedCount = 0;
          
            user.LockoutEnd = null;
        }







        public async Task<Result<UserDto>> LogInAsync(string Email, string Password, string DeviceId)
        {

            var user = await queryService.GetByEmailAsync(Email);
          

            if (user == null) return Result<UserDto>.Unauthorized(AuthErrorMessages.INVALID_CREDENTIALS);




            if (user.Status == AccountStatus.Suspended)
                return Result<UserDto>.Forbidden(
                    AuthErrorMessages.ACCOUNT_SUSPENDED);

            if (user.Status == AccountStatus.Closed)
                return Result<UserDto>.Forbidden(
                    AuthErrorMessages.ACCOUNT_CLOSED);

            if (!user.IsEmailConfirmed)
                return Result<UserDto>.Forbidden(AuthErrorMessages.EMAIL_NOT_CONFIRMED);


            if ( IsLockedOut(user))
            {
                return Result<UserDto>.Forbidden(AuthErrorMessages.ACCOUNT_LOCKED);
            }




            if (!CheckPassword(user, Password))
            {
                AccessFailed(user);
                await unitOfWork.Commit(); // persist failed attempt

                if (IsLockedOut(user))
                {
                    await unitOfWork.Commit(); // persist lockout reset if it just expired
                    return Result<UserDto>.Forbidden(AuthErrorMessages.ACCOUNT_LOCKED);
                }

                return Result<UserDto>.Unauthorized(AuthErrorMessages.INVALID_CREDENTIALS);
            }



            ResetAccessFailedCount(user);      // mutate user
            await unitOfWork.Commit();         // save user changes inside transaction

          

            return Result<UserDto>.Success(new UserDto
            {

                Email = Email,
                UserName = user.UserName,
                Id = user.Id,

            });


        }

        public async Task<Result<long>> RegisterAsync(string Email, string Password,string UserName)
        {


            var validationResult = validator.ValidateCredentials(Email, Password);   


            if(validationResult.IsSuccess== false && validationResult.ValidationErrors!=null)
            {
                return Result<long>.Validation(validationResult.ValidationErrors, "User registration failed due to validation errors.");
            }



            var userExists = await queryService.EmailExistsAsync(Email);

            if (userExists)
            {
                return Result<long>.Conflict(AuthErrorMessages.USER_ALREADY_EXISTS);
            }


            var hash = passwordHasher.HashWithSalt(Password);

            var user = new ApplicationUser
            {
   
                Email = Email,
                UserName = UserName,
                PasswordHash = hash.Hash,
                PasswordSalt = hash.Salt,


            };

            var userRole = await unitOfWork.GetRepository<Role>()
                .FirstOrDefaultAsync(r => r.Name =="User");

            if (userRole is null)
            {
                return Result<long>.Failure("Roles.UserRoleNotFound,The default user role is not configured.");
            }

            user.RoleId = userRole  .Id;


            var result = await commandService.CreateUserAsync(user);


            if (!result.IsSuccess)
            {
                return Result<long>.FromResult(result);
            }

      

            return Result<long>.Success(user.Id);
        }

    
       

      


    }
}
