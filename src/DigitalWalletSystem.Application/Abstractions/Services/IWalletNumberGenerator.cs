using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Abstractions.Services
{
    public interface IWalletNumberGenerator
    {
        Task<string> GenerateUniqueAsync(
            CancellationToken cancellationToken = default);
    }
}
