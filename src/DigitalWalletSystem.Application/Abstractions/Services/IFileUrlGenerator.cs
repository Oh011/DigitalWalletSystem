using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Abstractions.Services
{
    public interface IFileUrlGenerator
    {

        string? GetPublicUrl(string? filePath);
    }
}
