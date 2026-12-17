using DigitalWalletSystem.Application.Abstractions.Identity;
using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Common.Messages.Success;
using DigitalWalletSystem.Application.Features.Authentication.Commands;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Handlers.CommandHandlers
{
    internal class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Result>
    {


        private readonly IPasswordService passwordService;

        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly ITokenService tokenService;



        public ChangePasswordCommandHandler(IUnitOfWork unitOfWork, IPasswordService passwordService,ICurrentUserService currentUserService,ITokenService tokenService)
        {

            this.unitOfWork = unitOfWork;
            this.passwordService = passwordService;
            this.currentUserService = currentUserService;
            this.tokenService = tokenService;

        }
        public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {



            var userId = currentUserService.ApplicationUserId
         ?? throw new UnauthorizedAccessException("User is not authenticated.");


                var PasswordCahngeResult = await passwordService.
                      ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);



                if (PasswordCahngeResult.IsSuccess == false)
                {
                    await unitOfWork.RollbackTransactionAsync();
                    return Result.FromResult(PasswordCahngeResult);
                }


                var tokenRevokationResult = await tokenService.RevokeAllUserSessionsAsync(PasswordCahngeResult.Value);


                if (tokenRevokationResult.IsSuccess == false)
                    return tokenRevokationResult;
                


            return Result.Success(AuthSuccessMessages.PASSWORD_CHANGED);

        }
    }
}
