using DigitalWalletSystem.Shared.Dtos;
using DigitalWalletSystem.Shared.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Abstractions.Messaging.Email
{
    public interface IEmailService
    {


      public  Task<Result> SendEmailAsync(EmailMessage emailMessage);
    }
}
