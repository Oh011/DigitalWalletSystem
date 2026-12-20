using DigitalWalletSystem.Application.Abstractions.Identity;
using DigitalWalletSystem.Application.Features.Users.Dtos.Results;
using DigitalWalletSystem.Application.Features.Users.Interfaces;
using DigitalWalletSystem.Application.Features.Users.Queries;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Users.Handlers.Query
{
    internal class GetMyAccountStatusQueryHandler : IRequestHandler<GetMyAccountStatusQuery, Result<MyAccountStatusDto>>
    {

        private readonly IUserProfileQueryService userProfileQueryService;
        private readonly ICurrentUserService currentUserService;



        public GetMyAccountStatusQueryHandler(IUserProfileQueryService userProfileQueryService
            , ICurrentUserService currentUserService)
        {
            this.userProfileQueryService = userProfileQueryService;
            this.currentUserService = currentUserService;
        }
        public async Task<Result<MyAccountStatusDto>> Handle(
            GetMyAccountStatusQuery request,
            CancellationToken cancellationToken)
        {
            var userId = currentUserService.ApplicationUserId;

            if (userId == null)
                return Result<MyAccountStatusDto>.Unauthorized("User is not authenticated");

            var accountStatus = await userProfileQueryService.GetAccountStatusAsync(
                userId.Value,
                cancellationToken);

            if (accountStatus == null)
                return Result<MyAccountStatusDto>.NotFound("User profile not found");

            return Result<MyAccountStatusDto>.Success(accountStatus);
        }

    }

}