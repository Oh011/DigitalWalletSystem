using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Features.Authentication.Commands;
using DigitalWalletSystem.Application.Features.Authentication.Dtos.Results;
using DigitalWalletSystem.Domain.Entities;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Handlers.CommandHandlers
{
    internal class RefreshAccessTokenCommandHandler : IRequestHandler<RefreshAccessTokenCommand, Result<LoginResult>>
    {

        private readonly ITokenService tokenService;
        private readonly IUnitOfWork unitOfWork;


        public RefreshAccessTokenCommandHandler(ITokenService tokenService
            , IUnitOfWork unitOfWork)
        {
            this.tokenService = tokenService;
            this.unitOfWork = unitOfWork;
        }

        public async Task<Result<LoginResult>> Handle(RefreshAccessTokenCommand request, CancellationToken cancellationToken)
        {


           var rotationResult= await tokenService.RotateAccessTokenAsync(request.RefreshToken, request.DeviceId);


            if(rotationResult.IsSuccess == false)
            {
                return Result<LoginResult>.FromResult(rotationResult);
            }

            var userDto = rotationResult.Value;

            var refreshToken = await tokenService
                .IssueRefreshTokenForDeviceAsync(userDto.Id, request.DeviceId); // saves token changes inside transaction

            // Build response after transaction completes
            var accessToken = await tokenService.IssueAccessTokenAsync(userDto.Id, userDto.Email, userDto.UserName);




            var walletUser = await unitOfWork.GetRepository<WalletUser>()
            .FirstOrDefaultAsync(w => w.AuthUserId ==userDto.Id,
            w => new { WalletUserId = w.Id, KycStatus = w.KycStatus });


            var response = new LoginResult(
                    accessToken, refreshToken.Token,
                    refreshToken.Expiration,
           userDto.Id, userDto
           .UserName, userDto.Email, userDto.Role, userDto.AccountStatus,

           walletUser.WalletUserId, walletUser.KycStatus
                );




            return Result<LoginResult>.Success(response);
        }
    }
}   
