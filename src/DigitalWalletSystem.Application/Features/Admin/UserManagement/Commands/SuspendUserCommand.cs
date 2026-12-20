using DigitalWalletSystem.Application.Common.Interfaces;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Commands
{
    public record SuspendUserCommand(long UserId):IRequest<Result>,ITransactionalCommand;
}
