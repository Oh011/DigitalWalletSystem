using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Domain.Common
{
    public class BaseEntity
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
