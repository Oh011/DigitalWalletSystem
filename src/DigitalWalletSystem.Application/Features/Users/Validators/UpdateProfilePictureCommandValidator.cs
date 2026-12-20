using DigitalWalletSystem.Application.Features.Users.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Users.Validators
{

    public class UpdateProfilePictureCommandValidator
     : AbstractValidator<UpdateProfilePictureCommand>
    {
        private static readonly string[] AllowedContentTypes =
        {
        "image/jpeg",
        "image/png",
        "image/webp"
    };

        public UpdateProfilePictureCommandValidator()
        {
            RuleFor(x => x.File)
                .NotNull()
                .WithMessage("Profile picture is required.")
                .DependentRules(() =>
                {
                    RuleFor(x => x.File.Length)
                        .GreaterThan(0)
                        .WithMessage("File cannot be empty.")
                        .LessThanOrEqualTo(5 * 1024 * 1024)
                        .WithMessage("File size cannot exceed 5 MB.");

                    RuleFor(x => x.File.ContentType)
                        .Must(type => AllowedContentTypes.Contains(type))
                        .WithMessage("Only JPEG, PNG, and WebP images are allowed.");
                });
        }
    }

}
