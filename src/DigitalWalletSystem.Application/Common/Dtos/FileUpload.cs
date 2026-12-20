using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Common.Dtos
{
    public class FileUpload
    {
        public Stream Content { get; init; } = null!;
        public long Length { get; init; }
        public string ContentType { get; init; } = null!;
    }
}
