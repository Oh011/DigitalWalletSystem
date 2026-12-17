using DigitalWalletSystem.Application.Abstractions.Bcakground;
using DigitalWalletSystem.Application.Abstractions.Messaging.Email;
using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Abstractions.Services;
using DigitalWalletSystem.Application.Common.Errors;
using DigitalWalletSystem.Application.Common.Messages.Success;
using DigitalWalletSystem.Infrastructure.EmailTemplates.Builder;
using DigitalWalletSystem.Infrastructure.Identity.Access;
using DigitalWalletSystem.Infrastructure.Identity.Enums;
using DigitalWalletSystem.Infrastructure.Identity.Models;
using DigitalWalletSystem.Infrastructure.Identity.Security;
using DigitalWalletSystem.Infrastructure.Services;
using DigitalWalletSystem.Shared.Dtos;
using DigitalWalletSystem.Shared.Errors;
using DigitalWalletSystem.Shared.Results;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Identity.Services.Implementations
{
    internal class EmailVerificationService(IEmailTemplateBuilder templateBuilder, IUrlBuilder urlBuilder, IBackgroundJobQueue backGroundJobQueue, UserQueryService QueryService, Hasher hasher, IUnitOfWork unitOfWork) : IEmailVerificationService
    {



        public async Task<Result> ConfirmEmailAsync(string token)
        {

            var hashedInput = hasher.HashWithoutSalt(token);

            var tokenRecord = await unitOfWork.GetRepository<EmailConfirmationTokens>()
                .FirstOrDefaultAsync(t =>
                    t.TokenHash==hashedInput &&
                    !t.IsUsed &&
                    t.ExpiresAt > DateTime.UtcNow);



            if (tokenRecord == null)
                return Result.Validation(
                    AuthErrorMessages.INVALID_OR_EXPIRED_CONFIRMATION_CODE);


            var user = await QueryService.GetByIdAsync(tokenRecord.UserId);



            if (user.IsEmailConfirmed)
                return Result.Success(AuthSuccessMessages.EMAIL_ALREADY_CONFIRMED);



            if (tokenRecord.TokenHash != hashedInput)
                return Result.Validation(
                        AuthErrorMessages.INVALID_OR_EXPIRED_CONFIRMATION_CODE);




            tokenRecord.IsUsed = true;


            user.IsEmailConfirmed = true;

            if (user.Status == AccountStatus.PendingVerification)
            {
                user.Status = AccountStatus.Active;
            }

            await unitOfWork.Commit();

           

            return Result.Success(
                AuthSuccessMessages.EMAIL_CONFIRMED
        );
        }



       

    
        public async Task<Result<string>> PrepareConfirmationEmailAsync(string email)
        {
            

            var user=await QueryService.GetByEmailAsync(email);


            if (user == null)
                return Result<string>.NotFound(AuthErrorMessages.USER_NOT_FOUND);


            if (user.IsEmailConfirmed)
                return Result<string>.Success(AuthSuccessMessages.EMAIL_ALREADY_CONFIRMED);

            var UserId = user.Id;

            var stateRepo = unitOfWork.GetRepository<EmailVerificationState>();

            var state = await stateRepo.FirstOrDefaultAsync(x => x.UserId == UserId);

            if (state == null)
            {
                state = new EmailVerificationState
                {
                    UserId = UserId,
                    Email = email,
                    ResendCount = 0,
                    LastSentAt = null
                };

                await stateRepo.AddAsync(state);
            }

            if (state.LastSentAt.HasValue &&
     DateTime.UtcNow - state.LastSentAt.Value >= TimeSpan.FromHours(1))
            {
                state.ResendCount = 0;
            }



            if (state.ResendCount >= 5)
            {
                return Result<string>.Conflict(
                    "Too many requests. Try again later.");
            }



            var repo = unitOfWork.GetRepository<EmailConfirmationTokens>();



            var rawBytes = RandomNumberGenerator.GetBytes(64);
            var urlSafeToken = Base64UrlEncoder.Encode(rawBytes);  // this is your token string



            var activeTokens = await repo.ListAsync(
                token => token.UserId == UserId &&
                         !token.IsUsed &&
                         token.ExpiresAt > DateTime.UtcNow
            , false);

            foreach (var token in activeTokens)
            {
                token.IsUsed = true;
            }

            var newToken = new EmailConfirmationTokens
            {
                UserId = UserId,
                TokenHash = hasher.HashWithoutSalt(urlSafeToken),
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            await repo.AddAsync(newToken);



            state.ResendCount++;
            state.LastSentAt = DateTime.UtcNow;



            await unitOfWork.Commit();

            return Result<string>.Success(urlSafeToken);


 





        }

        public Result QueueConfirmationEmail(string userEmail,string token,string userName)
        {


            var body = templateBuilder.BuildEmailConfirmationTemplate(
                    urlBuilder.BuildEmailConfirmationUrl(token), userName);

            backGroundJobQueue.Enqueue<IEmailService>(e => e.SendEmailAsync(new EmailMessage
            {
                To = userEmail,
                Subject = "Confirm Your Email — Digital Wallet",
                Body = body,
                IsHtml = true
            }));


            return Result.Success("Confirmation email queued successfully.");
        }
    }
}
