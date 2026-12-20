using DigitalWalletSystem.Application.Abstractions.Services.files;
using DigitalWalletSystem.Application.Common.Dtos;
using DigitalWalletSystem.Shared.Results;
using SixLabors.ImageSharp;




namespace DigitalWalletSystem.Infrastructure.Services.FileStorage
{
    public class ImageContentValidator : IImageContentValidator
    {
        private const int MaxDimension = 2048;
        private const long MaxPixels = 20_000_000;

        public async Task<Result<ValidatedImageInfo>> ValidateImageAsync(
            Stream content,
            CancellationToken cancellationToken = default)
        {
            if (content == null || !content.CanRead)
                return Result<ValidatedImageInfo>.Validation("Invalid file stream.");

            if (!content.CanSeek)
                return Result<ValidatedImageInfo>.Validation("The file stream must support seeking.");

            try
            {
                content.Position = 0;

                // Detect the actual image format.
                var format = await Image.DetectFormatAsync(
                    content,
                    cancellationToken);

                if (format == null)
                    return Result<ValidatedImageInfo>.Validation("Unsupported image format.");

                var extension = format.Name.ToUpperInvariant() switch
                {
                    "JPEG" => ".jpg",
                    "PNG" => ".png",
                    "WEBP" => ".webp",
                    _ => null
                };

                if (extension == null)
                    return Result<ValidatedImageInfo>.Validation("Only JPEG, PNG, and WebP are allowed.");

                // Identify dimensions without fully decoding the image.
                content.Position = 0;

                var imageInfo = await Image.IdentifyAsync(
                    content,
                    cancellationToken);

                if (imageInfo == null)
                    return Result<ValidatedImageInfo>.Validation("Invalid image.");

                if (imageInfo.Width > MaxDimension ||
                    imageInfo.Height > MaxDimension)
                {
                    return Result<ValidatedImageInfo>.Validation("Image dimensions cannot exceed 2048 x 2048.");
                }

                if ((long)imageInfo.Width * imageInfo.Height > MaxPixels)
                    return Result<ValidatedImageInfo>.Validation("Image contains too many pixels.");

                // Decode the image to verify that its content is valid.
                content.Position = 0;

                using var image = await Image.LoadAsync(
                    content,
                    cancellationToken);

                // Reset so the storage service can read the entire file.
                content.Position = 0;

                return Result<ValidatedImageInfo>.Success(new ValidatedImageInfo
                {
                    Extension = extension
                });
            }
            catch (UnknownImageFormatException)
            {
                return Result<ValidatedImageInfo>.Validation("The uploaded file is not a valid image.");
            }
            catch (InvalidImageContentException)
            {
                return Result<ValidatedImageInfo>.Validation("The image content is invalid or corrupted.");
            }
            catch (NotSupportedException)
            {
                return Result<ValidatedImageInfo>.Validation("The image format is not supported.");
            }
        }

       
    }
}
