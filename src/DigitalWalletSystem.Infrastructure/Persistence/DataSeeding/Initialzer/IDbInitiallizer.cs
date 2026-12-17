using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Persistence.DataSeeding.Initialzer
{
    public interface IDbInitiallizer
    {

        public Task<bool> InitiallizerAsync();
    }
}
