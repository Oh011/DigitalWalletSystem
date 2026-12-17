
using DigitalWalletSystem.Infrastructure.Identity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DigitalWalletSystem.Infrastructure.Identity.Services.Interfaces
{
    internal interface IUserClaimsFactory
    {
        Task<List<Claim>> CreateClaimsAsync(long UserId, string email, string UserName);


    }
}
