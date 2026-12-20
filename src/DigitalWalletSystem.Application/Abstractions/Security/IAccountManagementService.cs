using DigitalWalletSystem.Shared.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Abstractions.Security
{
    public interface IAccountManagementService
    {
        Task<Result> SuspendAsync(
            long userId,
            CancellationToken cancellationToken);

        Task<Result> ReactivateAsync(
            long userId,
            CancellationToken cancellationToken);
    }
}
