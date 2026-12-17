using DigitalWalletSystem.Application.Features.Authentication.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Authentication.Validators
{

    public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
    {
        public LoginUserCommandValidator()
        {
            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Email format is invalid.")
                .MaximumLength(254).WithMessage("Email cannot exceed 254 characters.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MaximumLength(128).WithMessage("Password cannot exceed 128 characters.");

            RuleFor(x => x.DeviceId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Device ID is required.")
                .MaximumLength(200).WithMessage("Device ID cannot exceed 200 characters.");
        }
    }

}
