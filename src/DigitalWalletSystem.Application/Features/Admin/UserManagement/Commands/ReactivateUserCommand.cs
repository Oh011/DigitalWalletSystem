using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Commands
{
    public record ReactivateUserCommand(long UserId):IRequest<Result>;
}
