using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Identity.Dtos
{
    public class SecurityResult
    {
        public bool Succeeded { get; set; }

        public bool InvalidCredentials { get; set; } 
        public Dictionary<string, List<string>>? Errors { get; set; }
    }

}
