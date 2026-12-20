using DigitalWalletSystem.Application.Abstractions.Services.files;
using DigitalWalletSystem.Application.Features.Users.Dtos.Results;
using DigitalWalletSystem.Application.Features.Users.Interfaces;
using DigitalWalletSystem.Domain.Entities;
using DigitalWalletSystem.Infrastructure.Identity.Models;
using DigitalWalletSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace DigitalWalletSystem.Infrastructure.Services.Queries
{
    public class UserProfileQueryService : IUserProfileQueryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUrlGenerator _fileUrlGenerator;

        public UserProfileQueryService(ApplicationDbContext context, IFileUrlGenerator fileUrlGenerator)
        {
            _context = context;
            _fileUrlGenerator = fileUrlGenerator;
        }

        public async Task<MyAccountStatusDto?> GetAccountStatusAsync(long authUserId, CancellationToken cancellationToken)
        {
            return await (from WalletUser in _context.Set<WalletUser>()
                          join authUser in _context.Set<ApplicationUser>()
                          on WalletUser.AuthUserId equals authUser.Id
                          where authUser.Id == authUserId
                          select new MyAccountStatusDto
                          {
                              AccountStatus = authUser.Status,
                              IsEmailConfirmed=authUser.IsEmailConfirmed,
                              KycStatus = WalletUser.KycStatus
                          })
                          .AsNoTracking()
                          .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<MyProfileDto?> GetByAuthUserIdAsync(
            long authUserId,
            CancellationToken cancellationToken)
        {
            var profile = await (
    from walletUser in _context.Set<WalletUser>()
    join authUser in _context.Set<ApplicationUser>()
        on walletUser.AuthUserId equals authUser.Id
    where authUser.Id == authUserId
    select new
    {
        UserId = authUser.Id,
        WalletUserId = walletUser.Id,
        UserName = authUser.UserName,
        Email = authUser.Email,
        FirstName = walletUser.FirstName,
        LastName = walletUser.LastName,
        ProfilePicturePath = walletUser.ProfilePicturePath,
        AccountStatus = authUser.Status,
        KycStatus = walletUser.KycStatus,
        CreatedAt = walletUser.CreatedAt
    })
    .AsNoTracking()
    .FirstOrDefaultAsync(cancellationToken);

            if (profile is null)
                return null;

            return new MyProfileDto
            {
                UserId = profile.UserId,
                WalletUserId = profile.WalletUserId,
                UserName = profile.UserName,
                Email = profile.Email,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                ProfilePictureUrl = _fileUrlGenerator.GetPublicUrl(profile.ProfilePicturePath),
                AccountStatus = profile.AccountStatus,
                KycStatus = profile.KycStatus,
                CreatedAt = profile.CreatedAt
            };
        }
    }
}
