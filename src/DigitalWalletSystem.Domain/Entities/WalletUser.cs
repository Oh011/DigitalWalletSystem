using DigitalWalletSystem.Domain.Common;
using DigitalWalletSystem.Domain.Enums;
using DigitalWalletSystem.Shared.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Domain.Entities
{
    public class WalletUser:BaseEntity
    {

        public long Id { get; set; }    

        public string FirstName { get; set; }   

        public string LastName { get; set; }    

        public long AuthUserId { get; set; }

        public KycStatus KycStatus { get; set; } = KycStatus.NotStarted;
        public string ? ProfilePicturePath { get; set; }


  

        public string? PhoneNumber { get; set; }


        public string? Address { get; private set; }


        public ICollection<KycSubmission> KycSubmissions { get; private set; }
    = new List<KycSubmission>();

        private readonly HashSet<Wallet> _wallets = new();
        public IReadOnlyCollection<Wallet> Wallets => _wallets;

        public void AddWallet(Wallet wallet)
        {
            // Enforce domain rules here before adding
            _wallets.Add(wallet);
        }



        public Wallet CreateInitialWallet(
    Currency currency,
    string walletNumber)
        {
            if (_wallets.Any())
                throw new InvalidOperationException(
                    "Customer already has a wallet.");

            var wallet = Wallet.Create(
                currency,
                walletNumber,
                isPrimary: true);

            _wallets.Add(wallet);

            return wallet;
        }

        public Result<Wallet> AddWallet(
            Currency currency,
            string walletNumber)
        {


            if (KycStatus != KycStatus.Approved)
                return Result<Wallet>.Forbidden("User must complete KYC before adding additional wallets.");

            if (_wallets.Any(w => w.CurrencyId == currency.Id))
                return Result<Wallet>.Conflict("User already has a wallet for this currency.");


            var wallet = Wallet.Create(
                currency,
                walletNumber,
                isPrimary: false);

            _wallets.Add(wallet);

            return Result<Wallet>.Success(wallet);
        }




    }
}
