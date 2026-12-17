
using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Domain.Entities;
using DigitalWalletSystem.Infrastructure.Identity.Access;
using DigitalWalletSystem.Infrastructure.Identity.Services.Interfaces;
using System.Security.Claims;


namespace DigitalWalletSystem.Infrastructure.Identity.Services.Implementations
{
    internal class UserClaimsFactory : IUserClaimsFactory
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserQueryService userQueryService;
        


        public UserClaimsFactory(
            IUnitOfWork unitOfWork,UserQueryService userQueryService
            )
        {
            _unitOfWork = unitOfWork;
            this.userQueryService = userQueryService;

        }


        public async Task<List<Claim>> CreateClaimsAsync(
    long userId,
    string email,
    string userName)
        {
            var roles = await userQueryService.GetRoleNameByUserIdAsync(userId);

            long? walletUserId = null;

            if (roles == "User")
            {
                var walletUserRepository =
                    _unitOfWork.GetRepository<WalletUser>();

                walletUserId = await walletUserRepository
                    .FirstOrDefaultAsync(
                        w => w.AuthUserId == userId,
                        w => (long?)w.Id);

                if (walletUserId is null)
                    throw new InvalidOperationException(
                        "Customer profile not found.");
            }

            var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, userId.ToString()),
        new(ClaimTypes.Email, email),
        new(ClaimTypes.Name, userName),
        new(ClaimTypes.Role, roles)
    };

            if (walletUserId.HasValue)
            {
                claims.Add(new Claim(
                    CustomClaimTypes.WalletUserId,
                    walletUserId.Value.ToString()));
            }

            return claims;
        }



    }


    public static class CustomClaimTypes
    {
        public const string WalletUserId = "WalletUserId";
    }
}
