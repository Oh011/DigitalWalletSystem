using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Commands
{
    public record ResetPasswordCommand(
     string Token,
     string NewPassword
 ):IRequest<Result>;

}
