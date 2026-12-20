using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Abstractions.Services.files
{
    public interface IFileUrlGenerator
    {

        string? GetPublicUrl(string? filePath);
    }
}
