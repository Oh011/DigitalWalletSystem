using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Domain.Entities
{
    public class Currency
    {

        public int Id { get; set; }
        public string Code { get; set; } // "EGP", "USD"
        public string Name { get; set; } // "Egyptian Pound", "US Dollar"
        public decimal? ExchangeRateToBase { get; set; } // Optional, for conversion
    }
}
