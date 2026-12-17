using DigitalWalletSystem.Domain.Common;
using DigitalWalletSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;


namespace DigitalWalletSystem.Domain.Entities
{
    public class Wallet:BaseEntity
    {

        public long Id { get; set; }
        public long WalletUserId { get; set; }
        public virtual WalletUser WalletUser { get; set; } = null!;

        public decimal Balance { get; set; }


        public string? StatusReason { get; set; }


        public WalletStatus Status { get; set; } = WalletStatus.Active;
        public int CurrencyId { get; set; }
        public  Currency Currency { get; set; } = null!;

        public string WalletNumber { get; set; } = null!;


        public bool IsPrimary { get; set; }


        [Timestamp]
        public byte[] RowVersion { get; set; }



        internal static Wallet Create(
       Currency currency,
       string walletNumber,
       bool isPrimary)
        {
            ArgumentNullException.ThrowIfNull(currency);

            if (!currency.IsActive)
                throw new InvalidOperationException(
                    "Cannot create a wallet with an inactive currency.");

            if (string.IsNullOrWhiteSpace(walletNumber))
                throw new ArgumentException(
                    "Wallet number is required.",
                    nameof(walletNumber));

            return new Wallet
            {
                Currency = currency,
                CurrencyId = currency.Id,
                WalletNumber = walletNumber,
                Balance = 0m,
                Status = WalletStatus.Active,
                IsPrimary = isPrimary
            };
        }
    }
}
