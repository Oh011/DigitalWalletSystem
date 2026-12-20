using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Infrastructure.Options
{
    public class FileStorageOptions
    {
        public string RootPath { get; set; } = "Uploads";

        public string PublicBaseUrl { get; set; } = string.Empty;
    }
}
