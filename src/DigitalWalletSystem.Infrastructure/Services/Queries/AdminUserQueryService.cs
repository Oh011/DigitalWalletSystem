using DigitalWalletSystem.Application.Abstractions.Services.files;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Dtos.Internal;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Dtos.Results;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Enums;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Interfaces;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Queries;
using DigitalWalletSystem.Infrastructure.Persistence.Context;
using DigitalWalletSystem.Shared.Results;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Services.Queries
{
    public class AdminUserQueryService : IAdminUserQueryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileUrlGenerator _fileUrlGenerator;   

        public AdminUserQueryService(ApplicationDbContext context, IFileUrlGenerator fileUrlGenerator)
        {
            _context = context;
            _fileUrlGenerator = fileUrlGenerator;
        }


        public async Task<AdminUserDetailsDto?> GetUserDetailsAsync(
            long userId,
            CancellationToken cancellationToken)
        {
            var userDetails = await
                (from user in _context.Users.AsNoTracking()
                 join walletUser in _context.WalletUsers.AsNoTracking()
                     on user.Id equals walletUser.AuthUserId
                 where user.Id == userId
                 select new AdminUserDetailsDto
                 {
                     UserId = user.Id,
                     UserName = user.UserName,
                     IsEmailConfirmed = user.IsEmailConfirmed,
                     Email = user.Email,

                     FirstName = walletUser.FirstName,
                     LastName = walletUser.LastName,
                     PhoneNumber = walletUser.PhoneNumber,

                     AccountStatus = user.Status,
                     KycStatus = walletUser.KycStatus,

                     ProfilePictureUrl = walletUser.ProfilePicturePath,

                     CreatedAt = user.CreatedAt,
                     WalletUserId = walletUser.Id,

                     // Temporary projection; URL generation happens after SQL.
                     Wallets = walletUser.Wallets.Select(w =>
                         new AdminUserWalletDto
                         {
                             WalletId = w.Id,
                             WalletNumber = w.WalletNumber,
                             Balance = w.Balance,
                             CurrencyCode = w.Currency.Code,
                             Status = w.Status,
                             IsPrimary = w.IsPrimary
                         }).ToList()
                 })
                .FirstOrDefaultAsync(cancellationToken);

            if (userDetails is null)
                return null;

            userDetails.ProfilePictureUrl =
                _fileUrlGenerator.GetPublicUrl(
                    userDetails.ProfilePictureUrl);

            return userDetails;
        }


        public async Task<PaginatedResult<AdminUserListDto>> GetUsersAsync(
    AdminUsersFilter parameters,
    CancellationToken cancellationToken)
        {
            var query =
                from user in _context.Users.AsNoTracking()
                join walletUser in _context.WalletUsers.AsNoTracking()
                    on user.Id equals walletUser.AuthUserId
                select new AdminUserListDto
                {
                    UserId = user.Id,
                    WalletUserId = walletUser.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    FirstName = walletUser.FirstName,
                    LastName = walletUser.LastName,
                    AccountStatus = user.Status,
                    KycStatus = walletUser.KycStatus,
                    CreatedAt = user.CreatedAt
                };

            // 1. Filtering
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var search = parameters.SearchTerm.Trim();

                query = query.Where(u =>
                    u.UserName.Contains(search) ||
                    u.Email.Contains(search) ||
                    u.FirstName.Contains(search) ||
                    u.LastName.Contains(search));
            }

            if (parameters.AccountStatus.HasValue)
            {
                query = query.Where(u =>
                    u.AccountStatus == parameters.AccountStatus.Value);
            }

            if (parameters.KycStatus.HasValue)
            {
                query = query.Where(u =>
                    u.KycStatus == parameters.KycStatus.Value);
            }

            // 2. Get total count BEFORE pagination
            var totalCount = await query.CountAsync(cancellationToken);

            // 3. Sorting
            var orderedQuery = parameters.SortBy switch
            {
                UserSortBy.UserName => parameters.SortDescending
                    ? query.OrderByDescending(u => u.UserName)
                    : query.OrderBy(u => u.UserName),

                UserSortBy.Email => parameters.SortDescending
                    ? query.OrderByDescending(u => u.Email)
                    : query.OrderBy(u => u.Email),

                UserSortBy.FirstName => parameters.SortDescending
                    ? query.OrderByDescending(u => u.FirstName)
                    : query.OrderBy(u => u.FirstName),

                UserSortBy.LastName => parameters.SortDescending
                    ? query.OrderByDescending(u => u.LastName)
                    : query.OrderBy(u => u.LastName),

                _ => parameters.SortDescending
                    ? query.OrderByDescending(u => u.CreatedAt)
                    : query.OrderBy(u => u.CreatedAt)
            };


            orderedQuery = orderedQuery.ThenBy(u => u.UserId);

            // 5. Pagination
            var items = await orderedQuery
             .Skip((parameters.PageIndex - 1) * parameters.PageSize)
             .Take(parameters.PageSize)
             .ToListAsync(cancellationToken);

            // 6. Return result
            return new PaginatedResult<AdminUserListDto>(
                parameters.PageIndex,
                parameters.PageSize,
                totalCount,
                items);
        }
    }
}
