using DigitalWalletSystem.Domain.Common;
using DigitalWalletSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Domain.Entities
{
    public class Wallet:BaseEntity
    {

        public long Id { get; set; }
        public long WalletUserId { get; set; }
        public virtual WalletUser WalletUser { get; set; }

        public decimal Balance { get; set; }


        public WalletStatus Status { get; set; } = WalletStatus.Active;
        public int CurrencyId { get; set; }
        public  Currency Currency { get; set; }

        public string WalletNumber { get; set; } = Guid.NewGuid().ToString().Substring(0, 12);


        public bool IsPrimary { get; set; } = true;
    }
}
