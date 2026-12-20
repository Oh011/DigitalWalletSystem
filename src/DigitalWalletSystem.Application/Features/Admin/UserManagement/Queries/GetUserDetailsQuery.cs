using DigitalWalletSystem.Application.Features.Admin.UserManagement.Dtos.Results;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Admin.UserManagement.Queries
{
    public  record GetUserDetailsQuery(long UserId):IRequest<Result<AdminUserDetailsDto?>>
    {
    }
}
