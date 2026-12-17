using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Abstractions.Services
{
    public interface IAuthUrlBuilder
    {


        public string BuildEmailConfirmationUrl(string rawToken);

        public string BuildPasswordResetUrl(string rawToken);
    }
}
