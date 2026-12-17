using DigitalWalletSystem.Application.Common.Interfaces;
using DigitalWalletSystem.Application.Features.Users.Dtos.Results;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Users.Commands
{
    public record UpdateMyProfileCommand : IRequest<Result<MyProfileDto>>
    {
        public string FirstName { get; init; } = null!;
        public string LastName { get; init; } = null!;
        public string? PhoneNumber { get; init; }
    }
}
