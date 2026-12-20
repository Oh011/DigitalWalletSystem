using DigitalWalletSystem.Application.Common.Dtos;
using DigitalWalletSystem.Shared.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Abstractions.Services.files
{
    public interface IImageContentValidator
    {
        Task<Result<ValidatedImageInfo>> ValidateImageAsync(
            Stream content,
            CancellationToken cancellationToken = default);
    }
}
