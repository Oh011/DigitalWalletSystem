using System;
using System.Collections.Generic;
using System.Text;
using DigitalWalletSystem.Application.Features.Authentication.Commands;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace DigitalWalletSystem.Application.Features.Authentication.Validators
{

    public class RegisterCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterCommandValidator()
        {


            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email cannot be empty.")
                .EmailAddress().WithMessage("Email format is invalid.");



            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password cannot be empty.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm Password cannot be empty.")
                .Equal(x => x.Password).WithMessage("Passwords do not match.");

     

         
        }
    }
}
