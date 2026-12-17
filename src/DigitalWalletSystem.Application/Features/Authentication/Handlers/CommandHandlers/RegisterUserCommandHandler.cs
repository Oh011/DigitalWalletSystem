using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Security;
using DigitalWalletSystem.Application.Abstractions.Services;
using DigitalWalletSystem.Application.Common.Messages.Success;
using DigitalWalletSystem.Application.Features.Authentication.Commands;
using DigitalWalletSystem.Domain.Entities;
using DigitalWalletSystem.Domain.Enums;
using DigitalWalletSystem.Shared.Options;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using Microsoft.Extensions.Options;

namespace DigitalWalletSystem.Application.Features.Authentication.Handlers.CommandHandlers
{
    internal class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result>
    {

        private readonly IAuthenticationService _authenticationService;
        private readonly IUnitOfWork unitOfWork;

        private readonly WalletSystemOptions _options;

        private readonly IEmailVerificationService _emailVerificationService;


        private readonly IWalletNumberGenerator _walletNumberGenerator;

        public RegisterUserCommandHandler(IAuthenticationService authenticationService,
            IUnitOfWork unitOfWork, IEmailVerificationService emailVerificationService
            ,IOptions<WalletSystemOptions> options, IWalletNumberGenerator walletNumberGenerator)
        {

            this._authenticationService = authenticationService;

            this.unitOfWork = unitOfWork;
            this._emailVerificationService = emailVerificationService;
            this._options = options.Value;
            this._walletNumberGenerator = walletNumberGenerator;

        }

        public async Task<Result> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {


            var authResult = await _authenticationService.RegisterAsync(request.Email, request.Password, request.UserName);


            if (!authResult.IsSuccess)
                return authResult;

            var walletUserRepository = unitOfWork.GetRepository<WalletUser>();
            var walletRepository = unitOfWork.GetRepository<Wallet>();
            var currencyRepository = unitOfWork.GetRepository<Currency>();



            var currency = await currencyRepository
            .FirstOrDefaultAsync(
                x => x.Code == _options.BaseCurrencyCode
                     && x.IsActive);

            if (currency == null)
            {
                // This is a configuration/data integrity problem.
                throw new InvalidOperationException(
                    "The configured base currency was not found or is inactive.");
            }


            var walletUser = new WalletUser
            {
                AuthUserId = authResult.Value,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                

            };

            walletUser.CreateInitialWallet(currency,await _walletNumberGenerator.GenerateUniqueAsync());

            await walletUserRepository.AddAsync(walletUser);


            //Doamin User Creation and other related operations can be done here if needed


            var emailVerficationResult = await _emailVerificationService.PrepareConfirmationEmailAsync(request.Email);


            if (!emailVerficationResult.IsSuccess)
                return emailVerficationResult;
                        
            _emailVerificationService.QueueConfirmationEmail(
                request.Email,
                emailVerficationResult?.Value??string.Empty,
                request.UserName
            );


            return Result.Created(AuthSuccessMessages.USER_REGISTERED);

        }

    }
}
