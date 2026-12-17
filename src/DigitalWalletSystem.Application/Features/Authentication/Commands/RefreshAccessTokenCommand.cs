using DigitalWalletSystem.Application.Features.Authentication.Dtos.Results;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Commands
{
    public class RefreshAccessTokenCommand:IRequest<Result<LoginResult>>
    {



        public string ? RefreshToken { get;set ; }


        public string DeviceId { get; set; }

    }
}
