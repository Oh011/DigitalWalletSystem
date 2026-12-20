using DigitalWalletSystem.Application.Abstractions.Services.files;
using DigitalWalletSystem.Infrastructure.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace DigitalWalletSystem.Infrastructure.Services.FileStorage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _rootPath;

    public LocalFileStorage(
        IOptions<FileStorageOptions> options,
        IHostEnvironment environment)
    {
        var configuredRoot = options.Value.RootPath;

        if (string.IsNullOrWhiteSpace(configuredRoot) ||
            Path.IsPathRooted(configuredRoot))
        {
            throw new InvalidOperationException(
                "File storage root must be a valid relative path.");
        }

        _rootPath = Path.GetFullPath(
            Path.Combine(environment.ContentRootPath, configuredRoot));

        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveAsync(
        Stream content,
        string folder,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        if (!content.CanRead)
            throw new ArgumentException("Stream is not readable.", nameof(content));

        if (string.IsNullOrWhiteSpace(fileName) ||
            Path.GetFileName(fileName) != fileName)
        {
            throw new ArgumentException("Invalid file name.", nameof(fileName));
        }

        var directoryPath = GetSafePath(folder);

        Directory.CreateDirectory(directoryPath);

        var relativePath = Path.Combine(folder, fileName);
        var fullPath = GetSafePath(relativePath);

        try
        {
            await using var fileStream = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                useAsync: true);

            await content.CopyToAsync(
                fileStream,
                cancellationToken);

            return relativePath.Replace('\\', '/');
        }
        catch
        {
            // Remove a partially written file if the operation failed.
            try
            {
                File.Delete(fullPath);
            }
            catch
            {
                // Preserve the original exception.
            }

            throw;
        }
    }

    public Task DeleteAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var fullPath = GetSafePath(filePath);

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }

    private string GetSafePath(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) ||
            Path.IsPathRooted(relativePath))
        {
            throw new ArgumentException("Invalid file path.");
        }

        var segments = relativePath.Split(
            new[] { '/', '\\' },
            StringSplitOptions.RemoveEmptyEntries);

        if (segments.Length == 0 ||
            segments.Any(segment =>
                segment == "." ||
                segment == ".." ||
                segment.IndexOfAny(
                    Path.GetInvalidFileNameChars()) >= 0))
        {
            throw new ArgumentException("Invalid file path.");
        }

        var fullPath = Path.GetFullPath(
            Path.Combine(_rootPath, Path.Combine(segments)));

        var relativeToRoot = Path.GetRelativePath(
            _rootPath, fullPath);

        if (relativeToRoot == ".." ||
            relativeToRoot.StartsWith(
                ".." + Path.DirectorySeparatorChar,
                StringComparison.Ordinal) ||
            Path.IsPathRooted(relativeToRoot))
        {
            throw new UnauthorizedAccessException(
                "Access outside the storage directory is not allowed.");
        }

        return fullPath;
    }
}
