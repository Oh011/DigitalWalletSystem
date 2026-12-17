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
    internal class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, Result<MyProfileDto>>
    {

        private readonly IUserProfileQueryService userProfileQueryService;
        private readonly ICurrentUserService currentUserService;


        public GetMyProfileQueryHandler(IUserProfileQueryService userProfileQueryService
            ,ICurrentUserService currentUserService)
        {
            this.userProfileQueryService = userProfileQueryService;
            this.currentUserService = currentUserService;
        }



        public async Task<Result<MyProfileDto>> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
        {
            var userId = currentUserService.ApplicationUserId;
            if (userId == null)
                return Result<MyProfileDto>.Unauthorized("User is not authenticated");


            var profile = await userProfileQueryService.GetByAuthUserIdAsync(userId.Value, cancellationToken);

            if (profile == null)
                return Result<MyProfileDto>.NotFound("User profile not found");


            return Result<MyProfileDto>.Success(profile);



        }
    }
}
