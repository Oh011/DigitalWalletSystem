using DigitalWalletSystem.Shared.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Abstractions.Security
{
    public interface IEmailVerificationService
    {

        Task<Result<string>> PrepareConfirmationEmailAsync(string email);


        Result QueueConfirmationEmail( string userEmail, string token, string userName);

        Task<Result> ConfirmEmailAsync(string token);


    }
}
