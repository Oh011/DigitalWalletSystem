using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Identity.Enums
{
    public enum AccountStatus
    {
        PendingVerification = 1,
        Active = 2,
        Suspended = 3,
        Closed = 4
    }
}
