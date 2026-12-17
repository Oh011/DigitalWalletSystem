using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Domain.Enums
{
    public enum AccountStatus
    {
        PendingVerification = 1,
        Active = 2,
        Suspended = 3,
        Closed = 4
    }
}
