using DigitalWalletSystem.Application.Abstractions.Identity;
using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Features.Users.Commands;
using DigitalWalletSystem.Application.Features.Users.Dtos.Results;
using DigitalWalletSystem.Application.Features.Users.Interfaces;
using DigitalWalletSystem.Domain.Entities;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Users.Handlers.Command
{
    internal class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, Result<MyProfileDto>>
    {
        private readonly IUserProfileQueryService userProfileQueryService;
        private readonly IUnitOfWork unitOfWork;

        private readonly ICurrentUserService currentUserService;


        public UpdateMyProfileCommandHandler(IUserProfileQueryService userProfileQueryService, IUnitOfWork unitOfWork
            ,ICurrentUserService currentUserService)
        {
            this.userProfileQueryService = userProfileQueryService;
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }
        public async Task<Result<MyProfileDto>> Handle(
     UpdateMyProfileCommand request,
     CancellationToken cancellationToken)
        {
            var userId = currentUserService.ApplicationUserId;

            if (userId == null)
                return Result<MyProfileDto>.Unauthorized("User is not authenticated");

            var walletUserId = currentUserService.WalletUserId;

            if (walletUserId == null)
                return Result<MyProfileDto>.Forbidden("Customer profile is not available.");

            var repo = unitOfWork.GetRepository<WalletUser>();

            var user = await repo.FirstOrDefaultAsync(
                u => u.Id == walletUserId.Value);

            if (user == null)
                return Result<MyProfileDto>.NotFound("User profile not found");

            user.FirstName = request.FirstName.Trim();
            user.LastName = request.LastName.Trim();

            user.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : request.PhoneNumber.Trim();

            await unitOfWork.Commit(cancellationToken);

            var profile = await userProfileQueryService.GetByAuthUserIdAsync(
                userId.Value,
                cancellationToken);

            if (profile == null)
                return Result<MyProfileDto>.NotFound("User profile not found");

            return Result<MyProfileDto>.Success(profile);
        }
    }
}
