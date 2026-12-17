using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Features.Authentication.Commands;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Handlers.CommandHandlers
{
    internal class ResendConfirmationEmailCommandHandler : IRequestHandler<ResendConfirmationEmailCommand, Result>
    {

        private readonly IEmailVerificationService _emailVerificationService;


        public ResendConfirmationEmailCommandHandler(IEmailVerificationService emailVerificationService)
        {

            this._emailVerificationService = emailVerificationService;
        }
        public async Task<Result> Handle(ResendConfirmationEmailCommand request, CancellationToken cancellationToken)
        {


          return  await _emailVerificationService.PrepareConfirmationEmailAsync(request.Email);
        }
    }
}
