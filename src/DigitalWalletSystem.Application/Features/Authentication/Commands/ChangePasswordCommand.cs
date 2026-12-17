using DigitalWalletSystem.Application.Common.Interfaces;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Commands
{
    public record ChangePasswordCommand:IRequest<Result>,ITransactionalCommand
    {


        public string Email { get; init; }   


        public string CurrentPassword { get; init; } 


        public string NewPassword { get; init; }
    }
}
