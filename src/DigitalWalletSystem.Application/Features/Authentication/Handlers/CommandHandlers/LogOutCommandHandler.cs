using DigitalWalletSystem.Application.Abstractions.Identity;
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
    internal class LogOutCommandHandler : IRequestHandler<LogOutCommanad, Result>
    {



        private readonly ICurrentUserService currentUserService;
        private readonly ITokenService tokenService;


        public LogOutCommandHandler(ICurrentUserService currentUserService, ITokenService tokenService)
        {
            this.currentUserService = currentUserService;
            this.tokenService = tokenService;
        }

        public async Task<Result> Handle(LogOutCommanad request, CancellationToken cancellationToken)
        {

            var userId = currentUserService.ApplicationUserId
            ?? throw new UnauthorizedAccessException("User is not authenticated.");


            await tokenService.RevokeDeviceSessionAsync(request.RefreshToken);


            return Result.Success(AuthSuccessMessages.LOGOUT_SUCCESS);
        }
    }
}
