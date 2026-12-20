using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Features.Admin.UserManagement.Commands;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Handlers.Commands
{
    internal class ReactivateUserCommandHandler:IRequestHandler<ReactivateUserCommand, Result>
    {

        private readonly IAccountManagementService accountManagementService;

        public ReactivateUserCommandHandler(IAccountManagementService accountManagementService)
        {
            this.accountManagementService = accountManagementService;
        }


        public async Task<Result> Handle(ReactivateUserCommand request, CancellationToken cancellationToken)
        {
            var result = await accountManagementService.ReactivateAsync(request.UserId, cancellationToken);
            return result;
        }
    }
}
