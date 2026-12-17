using DigitalWalletSystem.Application.Common.Interfaces;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Commands
{
    public record RegisterUserCommand:IRequest<Result>,ITransactionalCommand
    {

        public string UserName { get; init; }

        public string FirstName { get; init; }
        public string LastName { get; init; }
        public string Email { get; init; }
        public string PhoneNumber { get; init; }
        public string Password { get; init; }
        public string ConfirmPassword { get; init; }

    }
}
