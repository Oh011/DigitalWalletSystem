using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Commands
{
    public class ResendConfirmationEmailCommand:IRequest<Result>
    {

        public string Email { get; init; }
    }
}
