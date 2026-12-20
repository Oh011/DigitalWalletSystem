using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Commands;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Handlers.Commands
{
    internal class SuspendUserCommandHandler : IRequestHandler<SuspendUserCommand, Result>
    {

        private readonly IAccountManagementService accountManagementService;
        private readonly ITokenService tokenService; 

        public SuspendUserCommandHandler(IAccountManagementService accountManagementService
            ,ITokenService tokenService)
        {
            this.accountManagementService = accountManagementService;
            this.tokenService = tokenService;
        }
        public async Task<Result> Handle(SuspendUserCommand request, CancellationToken cancellationToken)
        {

            var suspendResult = await accountManagementService.SuspendAsync(
        request.UserId, cancellationToken);

            if (!suspendResult.IsSuccess)
                return suspendResult;

            var revokeResult = await tokenService.RevokeAllUserSessionsAsync(
                request.UserId);

            if (!revokeResult.IsSuccess)
                return revokeResult;

            return Result.Success("User account suspended successfully.");
        }
    }
}
