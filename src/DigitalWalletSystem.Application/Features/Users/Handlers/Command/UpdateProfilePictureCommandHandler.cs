using DigitalWalletSystem.Application.Abstractions.Identity;
using DigitalWalletSystem.Application.Abstractions.Persistence;
using DigitalWalletSystem.Application.Abstractions.Services.files;
using DigitalWalletSystem.Application.Features.Users.Commands;
using DigitalWalletSystem.Application.Features.Users.Dtos.Results;
using DigitalWalletSystem.Application.Features.Users.Interfaces;
using DigitalWalletSystem.Domain.Entities;
using DigitalWalletSystem.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Features.Users.Handlers.Command
{
    internal class UpdateProfilePictureCommandHandler : IRequestHandler<UpdateProfilePictureCommand, Result<MyProfileDto>>
    {

        private readonly IUserProfileQueryService _userProfileQueryService;
        private readonly ICurrentUserService _currentUserService;

        private readonly IImageContentValidator fileContentValidator;

        private readonly IUnitOfWork unitOfWork;

        private IFileStorage fileStorage;


        public UpdateProfilePictureCommandHandler(IUserProfileQueryService userProfileQueryService
            , ICurrentUserService currentUserService
            , IFileStorage fileStorage, IUnitOfWork unitOfWork
            , IImageContentValidator fileContentValidator)
        {
            _userProfileQueryService = userProfileQueryService;
            _currentUserService = currentUserService;
            this.fileStorage = fileStorage;
            this.unitOfWork = unitOfWork;
            this.fileContentValidator = fileContentValidator;
        }
        public async Task<Result<MyProfileDto>> Handle(
      UpdateProfilePictureCommand request,
      CancellationToken cancellationToken)
        {
            var walletUserId = _currentUserService.WalletUserId;

            if (walletUserId == null)
                return Result<MyProfileDto>.Unauthorized("User is not authenticated");

            var repository = unitOfWork.GetRepository<WalletUser>();

            var walletUser = await repository.FirstOrDefaultAsync(
                u => u.Id == walletUserId.Value);

            if (walletUser == null)
                return Result<MyProfileDto>.NotFound("User profile not found");

            // 1. Validate the actual image content.
            var validationResult = await fileContentValidator.ValidateImageAsync(
                request.File.Content,
                cancellationToken);

            if (!validationResult.IsSuccess)
                return Result<MyProfileDto>.FromResult(validationResult);

            // 2. Generate a unique filename using the detected extension.
            var extension = validationResult.Value!.Extension;
            var fileName = $"{Guid.NewGuid()}{extension}";

            // 3. Keep the old relative path.
            var oldProfilePicturePath = walletUser.ProfilePicturePath;

            // 4. Save the new image.
            var newProfilePicturePath = await fileStorage.SaveAsync(
                request.File.Content,
                $"ProfilePictures/{walletUserId.Value}",
                fileName,
                cancellationToken);

            // 5. Update the entity.
            walletUser.ProfilePicturePath = newProfilePicturePath;

            // 6. Commit the database change.
            try
            {
                await unitOfWork.Commit(cancellationToken);
            }
            catch
            {
                // Best-effort cleanup. Do not replace the original exception.
                try
                {
                    await fileStorage.DeleteAsync(
                        newProfilePicturePath,
                        CancellationToken.None);
                }
                catch
                {
                    // Log cleanup failure here.
                }

                throw;
            }

            // 7. Delete the old image after successful commit.
            if (!string.IsNullOrWhiteSpace(oldProfilePicturePath))
            {
                try
                {
                    await fileStorage.DeleteAsync(
                        oldProfilePicturePath,
                        CancellationToken.None);
                }
                catch (Exception ex)
                {
                    // Log this failure. The profile update already succeeded.
                    // A background cleanup job can retry later.
                }
            }

            // 8. Return the updated profile.
            var profile = await _userProfileQueryService.GetByAuthUserIdAsync(
                _currentUserService.ApplicationUserId!.Value,
                cancellationToken);

            if (profile == null)
                throw new InvalidOperationException(
                    "User profile could not be retrieved after updating the picture.");

            return Result<MyProfileDto>.Success(profile);
        }

    }
           
}
