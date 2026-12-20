using DigitalWalletSystem.Application.Features.Users.Dtos.Results;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Users.Queries
{
    public record GetMyAccountStatusQuery
      : IRequest<Result<MyAccountStatusDto>>;
}
