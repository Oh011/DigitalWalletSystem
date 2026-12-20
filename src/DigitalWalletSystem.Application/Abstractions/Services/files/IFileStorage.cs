using System;
using System.Collections.Generic;
using System.Text;

namespace DigitalWalletSystem.Application.Abstractions.Services.files
{
    public  interface IFileStorage
    {

        Task<string> SaveAsync(
        Stream content,
        string folder,
        string fileName,
        CancellationToken cancellationToken = default);

        Task DeleteAsync(
            string filePath,
            CancellationToken cancellationToken = default);
    }
}
