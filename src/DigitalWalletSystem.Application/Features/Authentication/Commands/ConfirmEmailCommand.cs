using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Commands
{
    public record ConfirmEmailCommand:IRequest<Result>
    {

      
        public string Token { get; init; }  
    }
}
