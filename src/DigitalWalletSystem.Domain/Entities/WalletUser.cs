using DigitalWalletSystem.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Domain.Entities
{
    public class WalletUser:BaseEntity
    {

        public long Id { get; set; }    

        public string FisrtName { get; set; }   

        public string LastName { get; set; }    


        public string AuthUserId { get; set; }

        public string ProfileImage { get; set; }


        public string? PhoneNumber { get; set; }
        public bool IsVerified { get; set; } = false;


        public ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();  


        public string? PreferredCurrency { get; set; } = "EGP";


        public bool IsActive { get; set; } = true;
    }
}
