using DigitalWalletSystem.Application.Abstractions.Bcakground;
using DigitalWalletSystem.Application.Abstractions.Messaging.Email;
using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Abstractions.Services;
using DigitalWalletSystem.Application.Common.Messages.Success;
using DigitalWalletSystem.Application.Features.Authentication.Commands;
using DigitalWalletSystem.Shared.Dtos;
using DigitalWalletSystem.Shared.Results;
using MediatR;


namespace DigitalWalletSystem.Application.Features.Authentication.Handlers.CommandHandlers
{
    internal class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, Result>
    {

        private readonly IUnitOfWork unitOfWork;
        private readonly IPasswordService passwordService;

        private readonly ITokenService tokenService;    


        private readonly IEmailTemplateBuilder emailTemplateBuilder;


        private readonly IBackgroundJobQueue backgroundJobQueue;



        public ResetPasswordCommandHandler(IEmailTemplateBuilder emailTemplateBuilder, IBackgroundJobQueue backgroundJobQueue, IUnitOfWork unitOfWork, IPasswordService passwordService, ITokenService tokenService)
        {
            this.unitOfWork = unitOfWork;
            this.passwordService = passwordService;
            this.tokenService = tokenService;
            this.backgroundJobQueue = backgroundJobQueue;
            this.emailTemplateBuilder = emailTemplateBuilder;
        }



        public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            await unitOfWork.BeginTransactionAsync();


            try
            {


                var passwordRestResult = await passwordService.ResetPasswordAsync(request.Token, request.NewPassword);



                if (passwordRestResult.IsSuccess == false)
                {

                    await unitOfWork.RollbackTransactionAsync();
                    return Result.FromResult(passwordRestResult);

                }

                var user = passwordRestResult.Value;

                var tokenRevoactionResult = await tokenService.RevokeAllUserSessionsAsync(passwordRestResult.Value.Id);


                await unitOfWork.CommitTransactionAsync();
                // 7. optionally: notify user via email that their password was changed
                backgroundJobQueue.Enqueue<IEmailService>(e => e.SendEmailAsync(new EmailMessage
                {
                    To = user.Email,
                    Subject = "Your password was changed",
                    Body = emailTemplateBuilder.BuildPasswordChangedTemplate(user.UserName),
                    IsHtml = true
                }));

            }


            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync();
                return Result.Failure("An error occurred while resting Password ");
            }


            return Result.Success(AuthSuccessMessages.PASSWORD_RESET_SUCCESS);
        }
    }
}
