using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Features.Authentication.Commands;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Handlers.CommandHandlers
{
    internal class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, Result>
    {

        private readonly IPasswordService passwordService;


        public ForgotPasswordCommandHandler(IPasswordService passwordService)
        {
            this.passwordService = passwordService;
        }
        public async Task<Result> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {


            return await passwordService.ForgotPasswordAsync(request.email);


        }
    }
}
