using DigitalWalletSystem.Application.Abstractions.Identity;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Services.Authentication
{
    internal class CurrentUserService : ICurrentUserService
    {

        private readonly IHttpContextAccessor _httpContextAccessor; 
        

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public long? ApplicationUserId
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?
                    .User?
                    .FindFirst(ClaimTypes.NameIdentifier)?
                    .Value;

                if (value is null) return null;

                return long.TryParse(value, out var id) ? id : null;
            }
        }





        public string? Email =>
            _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value;

        public bool IsAuthenticated =>
              _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        public long? WalletUserId => GetLongClaim("WalletUserId");


        private long? GetLongClaim(string claimType)
        {
            var value = _httpContextAccessor.HttpContext?
                .User?
                .FindFirstValue(claimType);

            return long.TryParse(value, out var id)
                ? id
                : null;
        }
    }
}
