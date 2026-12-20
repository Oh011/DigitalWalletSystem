using DigitalWalletSystem.Application.Abstractions.Services;
using DigitalWalletSystem.Infrastructure.Options;
using DigitalWalletSystem.Shared.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Services.Authentication
{
    internal class AuthUrlBuilder:IAuthUrlBuilder
    {
        private readonly AppUrlOptions _options;
        public AuthUrlBuilder(IOptions<AppUrlOptions> options)
        {
            _options = options.Value;
        }

        public string BuildEmailConfirmationUrl(string rawToken)
        {
            return $"{_options.BaseUrl}/api/auth/confirm-email?token={Uri.EscapeDataString(rawToken)}";
        }

        public string BuildPasswordResetUrl(string rawToken)
        {
            return $"{_options.BaseUrl}/api/auth/reset-password?token={Uri.EscapeDataString(rawToken)}";
        }
    }
}
