using DigitalWalletSystem.Shared.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Services
{
    internal class UrlBuilder:IUrlBuilder
    {
        private readonly AppUrlOptions _options;
        public UrlBuilder(IOptions<AppUrlOptions> options)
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
