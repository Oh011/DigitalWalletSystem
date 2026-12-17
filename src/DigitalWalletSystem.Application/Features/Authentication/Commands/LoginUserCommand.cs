using DigitalWalletSystem.Application.Common.Interfaces;
using DigitalWalletSystem.Application.Features.Authentication.Dtos.Results;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Commands
{
    public record LoginUserCommand:IRequest<Result<LoginResult  >>
    {

        public string Email { get; init; }

        public string Password { get; init; }


        public string DeviceId { get; init; }   
    }
}
