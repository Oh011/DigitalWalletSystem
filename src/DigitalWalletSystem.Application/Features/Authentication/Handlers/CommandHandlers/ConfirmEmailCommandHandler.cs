using DigitalWalletSystem.Application.Abstractions.Identity;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Common.Errors;
using DigitalWalletSystem.Application.Features.Authentication.Commands;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Handlers.CommandHandlers
{
    internal class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand, Result>
    {

        private readonly IEmailVerificationService _emailVerificationService;



        public ConfirmEmailCommandHandler(IEmailVerificationService emailVerificationService)
        {

            this._emailVerificationService = emailVerificationService;
        }
        public async Task<Result> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {



            return await _emailVerificationService.ConfirmEmailAsync(request.Token);


        }
    }
}
