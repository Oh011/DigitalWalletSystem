using DigitalWalletSystem.Application.Abstractions.Services.files;
using DigitalWalletSystem.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Services.FileStorage
{
    internal class FileUrlGenerator : IFileUrlGenerator
    {
        private readonly FileStorageOptions _options;

        public FileUrlGenerator(IOptions<FileStorageOptions> options)
        {
            _options = options.Value;
        }

        public string? GetPublicUrl(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return null;

            return $"{_options.PublicBaseUrl.TrimEnd('/')}/{filePath.TrimStart('/')}";
        }
    }
}
