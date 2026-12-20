using DigitalWalletSystem.Application.Common.Dtos;
using DigitalWalletSystem.Application.Features.Users.Dtos.Results;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Users.Commands
{
    public record UpdateProfilePictureCommand(
    FileUpload File) : IRequest<Result<MyProfileDto>>;
}
