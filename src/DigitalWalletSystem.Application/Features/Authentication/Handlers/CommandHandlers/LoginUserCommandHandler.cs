using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Features.Authentication.Commands;
using DigitalWalletSystem.Application.Features.Authentication.Dtos.Results;
using DigitalWalletSystem.Domain.Entities;
using DigitalWalletSystem.Domain.Enums;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Handlers.CommandHandlers
{


    internal class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, Result<LoginResult  >>
    {



        private readonly ITokenService tokenService;
        private readonly IAuthenticationService _authenticationService;
        private readonly IUnitOfWork unitOfWork;


        public LoginUserCommandHandler(ITokenService tokenService, IAuthenticationService authenticationService, IUnitOfWork unitOfWork)
        {
            this.tokenService = tokenService;
            this._authenticationService = authenticationService;
            this.unitOfWork = unitOfWork;
        }
        public async Task<Result<LoginResult  >> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {

  
                var result = await _authenticationService.LogInAsync(request.Email, request.Password, request.DeviceId);
                if (result.IsSuccess == false)           
                    return Result<LoginResult >.FromResult(result);
                

                var refreshToken = await tokenService
                .IssueRefreshTokenForDeviceAsync(result.Value.Id, request.DeviceId); // saves token changes inside transaction

                // Build response after transaction completes
                var accessToken = await tokenService.IssueAccessTokenAsync(result.Value.Id, request.Email, result.Value.UserName);


                var walletUser = await unitOfWork.GetRepository<WalletUser>()
                .FirstOrDefaultAsync(w=>w.AuthUserId == result.Value.Id,
                w=> new {WalletUserId=w.Id,KycStatus=w.KycStatus});


            var response = new LoginResult(
                    accessToken, refreshToken.Token,
                    refreshToken.Expiration,
           result.Value.Id,result.Value
           .UserName,result.Value.Email,result.Value.Role,result.Value.AccountStatus,
  
           walletUser?.WalletUserId??null,walletUser?.KycStatus??null
                );




                return Result<LoginResult >.Success(response);


        }
    }
}
