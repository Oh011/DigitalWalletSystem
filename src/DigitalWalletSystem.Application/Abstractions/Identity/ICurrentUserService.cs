using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Abstractions.Identity
{




    public interface ICurrentUserService
    {


        long ? ApplicationUserId { get; }

        long? WalletUserId { get; } 
        string? Email { get; }
        bool IsAuthenticated { get; }
    }
}
