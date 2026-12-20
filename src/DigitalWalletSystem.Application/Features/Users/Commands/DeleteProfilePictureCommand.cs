using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Users.Commands
{
    public record DeleteProfilePictureCommand
     : IRequest<Result>;
}
