using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Services;
using DigitalWalletSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Services.Wallets
{
    public class WalletNumberGenerator : IWalletNumberGenerator
    {
        private readonly IUnitOfWork unitOfWork;

        public WalletNumberGenerator(
            IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<string> GenerateUniqueAsync(
            CancellationToken cancellationToken = default)
        {
            var _walletRepository = unitOfWork.GetRepository<Wallet>();
            const int maxAttempts = 5;

            for (int i = 0; i < maxAttempts; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var walletNumber = GenerateNumber();

                var exists = await _walletRepository.ExistsAsync(
                    x => x.WalletNumber == walletNumber);

                if (!exists)
                    return walletNumber;
            }

            throw new InvalidOperationException(
                "Unable to generate a unique wallet number.");
        }

        private static string GenerateNumber()
        {
            return RandomNumberGenerator
                .GetInt32(10000000, 99999999)
                .ToString()
                +
                RandomNumberGenerator
                .GetInt32(10000000, 99999999)
                .ToString();
        }
    }
}
